using NUnit.Framework;
using Penebusan.Combat;
using UnityEditor;
using UnityEngine;

namespace Penebusan.Tests.Combat
{
    public sealed class StageOneCombatTests
    {
        private FighterDefinition fighter;

        [SetUp]
        public void SetUp() => fighter = ScriptableObject.CreateInstance<FighterDefinition>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(fighter);

        private static void Advance(CombatSimulation sim, int ticks)
        {
            for (int i = 0; i < ticks; i++) sim.Step();
        }

        [TestCase("Pengikut", 500, 36, false)]
        [TestCase("Grezh", 900, 30, true)]
        public void AuthoredEncounterUsesApprovedConfiguration(string name, int hp, int interval, bool retak)
        {
            var encounter = AssetDatabase.LoadAssetAtPath<EncounterDefinition>(
                "Assets/_Game/Data/Encounters/ED_" + name + ".asset");
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.IsConfigured, Is.True);
            Assert.That(encounter.InitialAbilityTier, Is.Zero);
            Assert.That(encounter.DecisionIntervalTicks, Is.EqualTo(interval));
            Assert.That(encounter.HasRetakGuard, Is.EqualTo(retak));
            var sim = encounter.CreateSimulation();
            Assert.That(sim.First.Health, Is.EqualTo(800));
            Assert.That(sim.Second.Health, Is.EqualTo(hp));
        }

        [Test]
        public void EnemyApproachesThenAttacksOnlyOnCadenceAndInRange()
        {
            var sim = new CombatSimulation(fighter, fighter, 3f);
            var ai = new EnemyCombatController(30, 0, 41);
            for (int i = 0; i < 30; i++)
            {
                ai.Tick(sim, sim.Second, sim.First);
                sim.Step();
                Assert.That(sim.Second.State, Is.EqualTo(FighterState.Walk));
            }

            ai.Tick(sim, sim.Second, sim.First);
            sim.Step();
            Assert.That(sim.Second.State, Is.EqualTo(FighterState.Attack));
            Assert.That(sim.Second.CurrentMove.range, Is.GreaterThanOrEqualTo(
                Mathf.Abs(sim.Second.Position.x - sim.First.Position.x)));
        }

        [Test]
        public void EnemyNeverBuffersAnAttackWhileStunned()
        {
            var sim = new CombatSimulation(fighter, fighter, 0.85f);
            sim.Press(sim.First, Command.Light);
            Advance(sim, 24);
            Assert.That(sim.Second.State, Is.EqualTo(FighterState.Hitstun));
            var ai = new EnemyCombatController(36, 0, 41);
            ai.Tick(sim, sim.Second, sim.First);
            Advance(sim, 6);
            Assert.That(sim.Second.State, Is.EqualTo(FighterState.Idle));
        }

        [Test]
        public void FifthBlockedHitUsesFiftyPercentChipAndBreaksGuardForFortyTicks()
        {
            var sim = new CombatSimulation(fighter, fighter, 0.85f, retakGuard: true, awardEnergy: false);
            sim.Hold(sim.First, 0, false, true);
            for (int i = 1; i <= 5; i++)
            {
                int health = sim.First.Health;
                sim.Press(sim.Second, Command.Light);
                Advance(sim, 9);
                Assert.That(sim.First.Health, Is.EqualTo(health - 4 * i));
                Assert.That(sim.First.RetakStacks, Is.EqualTo(i == 5 ? 0 : i));
                if (i < 5)
                {
                    Assert.That(sim.First.State, Is.EqualTo(FighterState.Blockstun));
                    Advance(sim, 15);
                }
            }

            Assert.That(sim.First.GuardBroken, Is.True);
            Assert.That(sim.First.State, Is.EqualTo(FighterState.Hitstun));
            Advance(sim, 40);
            Assert.That(sim.First.State, Is.EqualTo(FighterState.Hitstun));
            sim.Step();
            Assert.That(sim.First.State, Is.EqualTo(FighterState.Guard));
            Assert.That(sim.First.GuardBroken, Is.False);
        }

        [Test]
        public void CleanHitAndThrowStackOnceAndRefreshSharedExpiry()
        {
            var sim = new CombatSimulation(fighter, fighter, 0.85f, retakGuard: true, awardEnergy: false);
            sim.Press(sim.Second, Command.Light);
            Advance(sim, 24);
            Assert.That(sim.First.RetakStacks, Is.EqualTo(1));
            Assert.That(sim.First.RetakExpiresAt, Is.EqualTo(9 + 180));
            sim.Hold(sim.First, 0, false, true);
            sim.Press(sim.Second, Command.Throw);
            Advance(sim, 12);
            Assert.That(sim.First.Health, Is.EqualTo(640));
            Assert.That(sim.First.RetakStacks, Is.EqualTo(2));
            Assert.That(sim.First.Energy, Is.Zero);
            Assert.That(sim.Second.Energy, Is.Zero);
            Advance(sim, 178);
            Assert.That(sim.First.RetakStacks, Is.EqualTo(2));
            sim.Step();
            Assert.That(sim.First.RetakStacks, Is.Zero);
        }

        [Test]
        public void WhiffsNeverStackAndStandardCombatDoesNotApplyRetak()
        {
            var whiff = new CombatSimulation(fighter, fighter, retakGuard: true);
            whiff.Press(whiff.Second, Command.Heavy);
            Advance(whiff, 47);
            Assert.That(whiff.First.RetakStacks, Is.Zero);
            var ordinary = new CombatSimulation(fighter, fighter, 0.85f);
            ordinary.Hold(ordinary.First, 0, false, true);
            ordinary.Press(ordinary.Second, Command.Light);
            Advance(ordinary, 9);
            Assert.That(ordinary.First.RetakStacks, Is.Zero);
            Assert.That(ordinary.First.Health, Is.EqualTo(796));
        }
    }
}
