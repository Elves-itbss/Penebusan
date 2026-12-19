using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using Penebusan.Campaign;
using Penebusan.Combat;
using Penebusan.Narrative;
using Penebusan.Persistence;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Penebusan.Tests.PlayMode
{
    public sealed class StageOneCampaignTests
    {
        private string directory;
        private CampaignSaveStore store;

        [SetUp]
        public void SetUp()
        {
            directory = Path.Combine(Path.GetTempPath(), "penebusan-flow-" + Guid.NewGuid().ToString("N"));
            store = new CampaignSaveStore(directory);
            SliceRuntime.UseFlow(new CampaignFlow(store));
        }

        [TearDown]
        public void TearDown()
        {
            SliceRuntime.UseFlow(null);
            if (!Directory.Exists(directory)) return;
            foreach (string name in new[] { "campaign.json", "campaign.json.bak", "campaign.json.tmp" })
                File.Delete(Path.Combine(directory, name));
            Directory.Delete(directory);
        }

        [UnityTest]
        public IEnumerator BootstrapMenuNarrativeCombatCheckpointsAndTraining()
        {
            yield return SceneManager.LoadSceneAsync("Assets/_Game/Scenes/Core/Bootstrap.unity");
            yield return WaitFor(SliceScene.Menu);
            Assert.That(FindButton("Continue").interactable, Is.False);
            Assert.That(FindButton("Training").interactable, Is.False);
            Click("Settings");
            Assert.That(FindButton("Toggle Fullscreen").interactable, Is.True);
            Click("Back");
            Click("New Story");
            yield return WaitFor(SliceScene.Narrative);
            Assert.That(Saved().nextEncounterId, Is.EqualTo(CampaignProgress.Pengikut));
            yield return FinishNarrative(SliceScene.Combat, 3);
            var match = Match();
            SetHealth(match.Simulation.First, 0);
            yield return Until(() => match.Finished);
            Assert.That(match.RafaelWonRound, Is.False);
            Assert.That(Saved().nextEncounterId, Is.EqualTo(CampaignProgress.Pengikut));
            Click("R Retry");
            Assert.That(match.Simulation.First.Health, Is.EqualTo(800));
            Assert.That(match.Finished, Is.False);
            SetHealth(match.Simulation.Second, 0);
            yield return Until(() => Saved().nextEncounterId == CampaignProgress.Grezh);
            Click("Continue Story");
            yield return WaitFor(SliceScene.Narrative);
            yield return FinishNarrative(SliceScene.Combat, 2);
            match = Match();
            SetHealth(match.Simulation.Second, 0);
            yield return Until(() => match.RafaelWins == 1);
            Assert.That(match.Finished, Is.False);
            Assert.That(Saved().powerTier, Is.Zero);
            Click("Next Round");
            Assert.That(match.Simulation.Second.Health, Is.EqualTo(900));
            SetHealth(match.Simulation.Second, 0);
            yield return Until(() => Saved().stageOneComplete);
            Click("Continue Story");
            yield return WaitFor(SliceScene.Narrative);
            yield return FinishNarrative(SliceScene.Menu, 2);

            string primary = Path.Combine(directory, "campaign.json");
            byte[] checkpoint = File.ReadAllBytes(primary);
            // Replace the runtime coordinator to exercise resume from disk without cached progress.
            SliceRuntime.UseFlow(new CampaignFlow(new CampaignSaveStore(directory)));
            Click("Continue");
            yield return WaitFor(SliceScene.Narrative);
            Assert.That(SliceRuntime.Flow.PowerTier, Is.EqualTo(1));
            yield return FinishNarrative(SliceScene.Menu, 2);
            Click("New Story");
            Assert.That(FindButton("Replace Campaign").interactable, Is.True);
            Click("Back");
            Click("Training");
            yield return WaitFor(SliceScene.Training);
            match = Match();
            Assert.That(match.IsTraining, Is.True);
            Assert.That(match.Simulation.First.CanParry, Is.True);
            Assert.That(match.Simulation.First.MaxHealth, Is.EqualTo(840));
            var sim = match.Simulation;
            sim.Hold(sim.First, 1, false, false);
            int initialEnergy = sim.First.Energy;
            // Drive the shared simulation directly so the fixture is independent of OS keyboard input.
            for (int i = 0; i < 78; i++) sim.Step();
            sim.Hold(sim.First, 0, false, false);
            sim.Press(sim.First, Command.Light);
            for (int i = 0; i < 10; i++) sim.Step();
            Assert.That(sim.First.Energy, Is.GreaterThan(initialEnergy));
            Assert.That(sim.Second.Health, Is.EqualTo(sim.Second.MaxHealth));
            Click("R Retry");
            Assert.That(match.Simulation.First.Energy, Is.Zero);
            Assert.That(match.Simulation.First.CanParry, Is.True);
            Click("Main Menu");
            yield return WaitFor(SliceScene.Menu);
            CollectionAssert.AreEqual(checkpoint, File.ReadAllBytes(primary));
        }

        [UnityTest]
        public IEnumerator TrainingAtInitialCheckpointKeepsParryLocked()
        {
            Assert.That(SliceRuntime.Flow.NewStory(false, out _), Is.True);
            SliceRuntime.Flow.ReturnToMenu();
            yield return SceneManager.LoadSceneAsync(SliceRuntime.ScenePath(SliceScene.Menu));
            yield return null;
            Click("Training");
            yield return WaitFor(SliceScene.Training);
            var match = Match();
            Assert.That(match.IsTraining, Is.True);
            Assert.That(match.Simulation.First.CanParry, Is.False);
            Assert.That(match.Simulation.First.MaxHealth, Is.EqualTo(800));
            Assert.That(Saved().nextEncounterId, Is.EqualTo(CampaignProgress.Pengikut));
        }

        private CampaignProgress Saved()
        {
            Assert.That(store.Load(out var progress), Is.EqualTo(SaveStatus.Valid));
            return progress;
        }

        private static EncounterMatch Match() => Object.FindObjectOfType<CampaignBattleScreen>().Combat.Match;

        private static void SetHealth(CombatSimulation.Fighter fighter, int health) =>
            typeof(CombatSimulation.Fighter).GetProperty(nameof(fighter.Health)).SetValue(fighter, health);

        private static Button FindButton(string name)
        {
            var go = GameObject.Find(name);
            Assert.That(go, Is.Not.Null, name);
            return go.GetComponent<Button>();
        }

        private static void Click(string name)
        {
            Button button = FindButton(name);
            Assert.That(button.interactable, Is.True, name);
            button.onClick.Invoke();
        }

        private static IEnumerator FinishNarrative(SliceScene destination, int count)
        {
            var narrative = Object.FindObjectOfType<NarrativeScreen>();
            Assert.That(narrative.IsConfigured, Is.True);
            for (int i = 0; i < count; i++) narrative.Advance();
            yield return WaitFor(destination);
        }

        private static IEnumerator WaitFor(SliceScene destination)
        {
            yield return Until(() => SceneManager.GetActiveScene().path == SliceRuntime.ScenePath(destination));
            yield return null;
            Assert.That(SceneManager.sceneCount, Is.EqualTo(1));
        }

        private static IEnumerator Until(Func<bool> condition)
        {
            float deadline = Time.realtimeSinceStartup + 10;
            while (!condition())
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline));
                yield return null;
            }
        }
    }
}
