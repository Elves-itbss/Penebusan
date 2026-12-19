using NUnit.Framework;
using Penebusan.Combat;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Penebusan.Tests.Combat
{
    public sealed class EncounterMatchTests
    {
        private static EncounterDefinition Load(string name) => AssetDatabase.LoadAssetAtPath<EncounterDefinition>(
            "Assets/_Game/Data/Encounters/ED_" + name + ".asset");

        private static void SetHealth(CombatSimulation.Fighter fighter, int value) =>
            typeof(CombatSimulation.Fighter).GetProperty(nameof(fighter.Health)).SetValue(fighter, value);

        [TestCase("Pengikut", 1)]
        [TestCase("Grezh", 2)]
        public void AuthoredRoundRules(string name, int wins)
        {
            var match = new EncounterMatch(Load(name), new StageOneProgression());
            Assert.That(match.RequiredWins, Is.EqualTo(wins));
            Assert.That(match.RemainingTicks, Is.EqualTo(9000));
        }

        [TestCase(400, 250, false)]
        [TestCase(401, 250, true)]
        [TestCase(450, 300, false)]
        public void TimeoutComparesPercentagesAndAwardsTiesToOpponent(int hp, int enemyHp, bool win)
        {
            var encounter = Object.Instantiate(Load("Pengikut"));
            try
            {
                var serialized = new SerializedObject(encounter);
                serialized.FindProperty("roundSeconds").intValue = 1;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                var progression = new StageOneProgression();
                var match = new EncounterMatch(encounter, progression);
                SetHealth(match.Simulation.First, hp);
                SetHealth(match.Simulation.Second, enemyHp);
                match.TogglePause();
                match.Step();
                Assert.That(match.RemainingTicks, Is.EqualTo(60));
                match.TogglePause();
                for (int i = 0; i < 60; i++) match.Step();
                Assert.That(match.Result, Is.EqualTo(RoundEnd.Timeout));
                Assert.That(match.RafaelWonRound, Is.EqualTo(win));
                Assert.That(progression.Tier, Is.Zero);
                Assert.That(match.Finished, Is.True);
                match.Retry();
                Assert.That(match.RafaelWins + match.OpponentWins, Is.Zero);
                Assert.That(match.Simulation.First.Health, Is.EqualTo(800));
                Assert.That(match.Simulation.First.Energy, Is.Zero);
                Assert.That(match.RemainingTicks, Is.EqualTo(60));
            }
            finally { Object.DestroyImmediate(encounter); }
        }

        [Test]
        public void GrezhNeedsTwoWinsAndUnlockPersistsAcrossRetryAndPractice()
        {
            var progression = new StageOneProgression();
            var encounter = Load("Grezh");
            var match = new EncounterMatch(encounter, progression);
            Assert.Throws<System.InvalidOperationException>(() => new EncounterMatch(encounter, progression, true));

            SetHealth(match.Simulation.Second, 0);
            match.Step();
            Assert.That(match.Result, Is.EqualTo(RoundEnd.Knockout));
            Assert.That(match.Finished, Is.False);
            Assert.That(progression.Tier, Is.Zero);
            long endedAt = match.Simulation.Tick;
            match.Step();
            Assert.That(match.Simulation.Tick, Is.EqualTo(endedAt));
            match.NextRound();
            Assert.That(match.RoundNumber, Is.EqualTo(2));
            Assert.That(match.Simulation.Second.Health, Is.EqualTo(900));
            Assert.That(match.Simulation.First.Energy, Is.Zero);
            Assert.That(match.Simulation.First.CanParry, Is.False);
            SetHealth(match.Simulation.First, 0);
            match.Step();
            match.NextRound();
            Assert.That(match.RoundNumber, Is.EqualTo(3));
            Assert.That(progression.Tier, Is.Zero);
            SetHealth(match.Simulation.Second, 0);
            match.Step();
            Assert.That(match.Finished, Is.True);
            Assert.That(progression.Tier, Is.EqualTo(1));
            match.Retry();
            Assert.That(match.Simulation.First.MaxHealth, Is.EqualTo(840));
            Assert.That(match.Simulation.First.CanParry, Is.True);
            Assert.That(new EncounterMatch(encounter, progression, true).IsPractice, Is.True);
        }

        [TestCase(0, 1, Command.Light, 796, false)]
        [TestCase(1, 1, Command.Light, 836, false)]
        [TestCase(1, 2, Command.Light, 840, true)]
        [TestCase(1, 4, Command.Throw, 720, false)]
        public void ParryWindowGuardFallbackAndThrowBypass(int tier, int pressTick, Command move, int hp, bool parried)
        {
            var definition = Load("Pengikut").Rafael;
            var sim = new CombatSimulation(definition, definition, 0.85f, rafaelTier: tier);
            sim.Press(sim.Second, move);
            int contactTick = definition.GetMove(move).startup + 1;
            for (int i = 1; i <= contactTick; i++)
            {
                if (i == pressTick)
                {
                    sim.Hold(sim.First, 0, false, true);
                    sim.PressGuard(sim.First);
                }
                sim.Step();
            }
            Assert.That(sim.First.Health, Is.EqualTo(hp));
            Assert.That(sim.Second.State == FighterState.Hitstun, Is.EqualTo(parried));
            Assert.That(sim.Second.Energy, Is.EqualTo(move == Command.Throw ? 10 : 0));
            Assert.That(sim.First.Energy, Is.EqualTo(move == Command.Throw ? 5 : 0));
            if (!parried) return;
            for (int i = 0; i < 30; i++)
            {
                sim.Step();
                Assert.That(sim.Second.State, Is.EqualTo(FighterState.Hitstun));
            }
            sim.Step();
            Assert.That(sim.Second.State, Is.EqualTo(FighterState.Idle));
        }

        [Test]
        public void HoldingGuardDoesNotReopenParryUntilReleaseAndRepress()
        {
            var definition = Load("Grezh").Rafael;
            var sim = new CombatSimulation(definition, definition, rafaelTier: 1);
            sim.Hold(sim.First, 0, false, true);
            sim.PressGuard(sim.First);
            for (int i = 0; i < 8; i++)
            {
                sim.Step();
                Assert.That(sim.First.IsParrying, Is.True);
            }
            sim.PressGuard(sim.First);
            sim.Step();
            Assert.That(sim.First.IsParrying, Is.False);
            Assert.That(sim.First.State, Is.EqualTo(FighterState.Guard));
            sim.Hold(sim.First, 0, false, false);
            sim.Step();
            sim.Hold(sim.First, 0, false, true);
            sim.PressGuard(sim.First);
            sim.Step();
            Assert.That(sim.First.IsParrying, Is.True);
        }

        [Test]
        public void EligibleHitsAwardEnergyOnceAndClampAtOneHundred()
        {
            var definition = Load("Pengikut").Rafael;
            var sim = new CombatSimulation(definition, definition, 0.85f);
            for (int hit = 1; hit <= 12; hit++)
            {
                sim.Press(sim.First, Command.Light);
                for (int tick = 0; tick < 24; tick++) sim.Step();
                Assert.That(sim.First.Energy, Is.EqualTo(Mathf.Min(100, hit * 10)));
                Assert.That(sim.Second.Energy, Is.EqualTo(hit * 5));
            }
        }

        [Test]
        public void HudBindsStatsAndControlsAndFitsAt720p()
        {
            var go = new GameObject("HUD Test", typeof(RectTransform));
            try
            {
                var hud = go.AddComponent<CombatHud>();
                var progression = new StageOneProgression();
                var match = new EncounterMatch(Load("Grezh"), progression);
                hud.Bind(match.TogglePause, match.Retry, match.NextRound, () => {}, () => {}, () => {});
                hud.Show(match, progression);
                var stats = go.transform.Find("Combat Status/Fighters").GetComponent<Text>();
                Assert.That(stats.text,
                    Does.Contain("HP 800/800").And.Contain("900/900").And.Contain("HE 0/100"));
                Assert.That(stats.preferredWidth, Is.LessThan(stats.rectTransform.rect.width));
                hud.Show(new EncounterMatch(Load("Pengikut"), progression), progression);
                Assert.That(stats.preferredWidth, Is.LessThan(stats.rectTransform.rect.width));
                hud.Show(match, progression);
                Assert.That(go.transform.Find("Combat Status/Round").GetComponent<Text>().text, Does.Contain("02:30"));
                var controls = go.transform.Find("Combat Controls");
                Assert.That(controls.Find("P Parry Practice").GetComponent<Button>().interactable, Is.False);
                controls.Find("Esc Pause").GetComponent<Button>().onClick.Invoke();
                hud.Show(match, progression);
                Assert.That(go.transform.Find("Combat Status/Result").GetComponent<Text>().text, Is.EqualTo("Paused"));
                var scaler = go.GetComponent<CanvasScaler>();
                Assert.That(scaler.referenceResolution, Is.EqualTo(new Vector2(1920, 1080)));
                Assert.That(scaler.uiScaleMode, Is.EqualTo(CanvasScaler.ScaleMode.ScaleWithScreenSize));
                float scale = 1280f / scaler.referenceResolution.x;
                var top = (RectTransform)go.transform.Find("Combat Status");
                var bottom = (RectTransform)controls;
                Assert.That(Mathf.Max(top.rect.width, bottom.rect.width) * scale, Is.LessThan(1280));
                Assert.That((top.rect.height + bottom.rect.height + 32f) * scale, Is.LessThan(720));
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
