using System;
using System.IO;
using NUnit.Framework;
using Penebusan.Campaign;
using Penebusan.Persistence;
using UnityEngine;

namespace Penebusan.Tests.EditMode
{
    public sealed class CampaignSaveTests
    {
        private string directory;
        private string primary;
        private CampaignSaveStore store;

        [SetUp]
        public void SetUp()
        {
            directory = Path.Combine(Path.GetTempPath(), "penebusan-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            primary = Path.Combine(directory, "campaign.json");
            store = new CampaignSaveStore(directory);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (string file in new[] { primary, primary + ".bak", primary + ".tmp" }) File.Delete(file);
            Directory.Delete(directory);
        }

        [Test]
        public void FreshCampaignAndTrainingRequireAValidCheckpoint()
        {
            var flow = new CampaignFlow(store);
            Assert.That(flow.InspectSave(), Is.EqualTo(SaveStatus.Missing));
            Assert.That(flow.ContinueStory(), Is.False);
            Assert.That(flow.EnterTraining(), Is.False);
            Assert.That(flow.NewStory(false, out _), Is.True);
            Assert.That(flow.CurrentCheckpoint, Is.EqualTo(Checkpoint.Opening));
            Assert.That(new CampaignFlow(store).EnterTraining(), Is.True);
            Assert.That(flow.NewStory(false, out _), Is.False);
        }

        [Test]
        public void MalformedUnsupportedAndInconsistentSavesAreRejected()
        {
            File.WriteAllText(primary, "{ invalid");
            Assert.That(store.Load(out _), Is.EqualTo(SaveStatus.Invalid));
            var save = CampaignProgress.At(Checkpoint.GrezhEntry);
            save.schemaVersion = 2;
            File.WriteAllText(primary, JsonUtility.ToJson(save));
            Assert.That(store.Load(out _), Is.EqualTo(SaveStatus.Invalid));
            save.schemaVersion = 1;
            save.powerTier = 1;
            File.WriteAllText(primary, JsonUtility.ToJson(save));
            Assert.That(store.Load(out _), Is.EqualTo(SaveStatus.Invalid));
        }

        [Test]
        public void InterruptedWriteIsIgnoredAndCorruptPrimaryRecoversLastGoodBackup()
        {
            Assert.That(store.TrySave(CampaignProgress.At(Checkpoint.Opening), out _), Is.True);
            Assert.That(store.TrySave(CampaignProgress.At(Checkpoint.GrezhEntry), out _), Is.True);
            File.WriteAllText(primary + ".tmp", "interrupted");
            Assert.That(store.Load(out var current), Is.EqualTo(SaveStatus.Valid));
            Assert.That(current.nextEncounterId, Is.EqualTo(CampaignProgress.Grezh));
            File.WriteAllText(primary, "{ truncated");
            Assert.That(store.Load(out var backup), Is.EqualTo(SaveStatus.RecoveredBackup));
            Assert.That(backup.nextEncounterId, Is.EqualTo(CampaignProgress.Pengikut));
            Assert.That(store.TrySave(CampaignProgress.At(Checkpoint.GrezhEntry), out _), Is.True);
            Assert.That(store.Load(out current), Is.EqualTo(SaveStatus.Valid));
            Assert.That(current.nextEncounterId, Is.EqualTo(CampaignProgress.Grezh));
            Assert.That(File.ReadAllText(primary + ".bak"), Does.Contain("stage1-opening"));
        }

        [Test]
        public void WrongEncounterCannotAdvanceAndCompletedSaveRestoresUnlockInFreshSession()
        {
            var flow = new CampaignFlow(store);
            Assert.That(flow.NewStory(false, out _), Is.True);
            Assert.That(flow.RecordEncounterVictory(CampaignProgress.Pengikut, out _), Is.False);
            flow.FinishNarrative();
            Assert.That(flow.RecordEncounterVictory(CampaignProgress.Grezh, out _), Is.False);
            Assert.That(flow.RecordEncounterVictory(CampaignProgress.Pengikut, out _), Is.True);
            flow.FinishNarrative();
            Assert.That(flow.RecordEncounterVictory(CampaignProgress.Grezh, out _), Is.True);
            var reopened = new CampaignFlow(new CampaignSaveStore(directory));
            Assert.That(reopened.ContinueStory(), Is.True);
            Assert.That(reopened.CurrentCheckpoint, Is.EqualTo(Checkpoint.StageOneComplete));
            Assert.That(reopened.PowerTier, Is.EqualTo(1));
            Assert.That(store.Load(out var progress), Is.EqualTo(SaveStatus.Valid));
            Assert.That(progress.unlockedAbilities, Is.EqualTo(new[] { CampaignProgress.Parry }));
            Assert.That(progress.entryHp, Is.EqualTo(840));
            reopened.FinishNarrative();
            Assert.That(reopened.Route, Is.EqualTo(SliceScene.Menu));
            Assert.That(reopened.NewStory(false, out _), Is.False);
            Assert.That(reopened.NewStory(true, out _), Is.True);
            Assert.That(reopened.PowerTier, Is.Zero);
        }
    }
}
