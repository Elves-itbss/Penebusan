using Penebusan.Persistence;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Penebusan.Campaign
{
    public enum SliceScene { Menu, Narrative, Combat, Training }

    public sealed class CampaignFlow
    {
        private readonly CampaignSaveStore store;
        public CampaignFlow(CampaignSaveStore store) => this.store = store;

        public Checkpoint CurrentCheckpoint { get; private set; }
        public SliceScene Route { get; private set; }
        public int PowerTier { get; private set; }
        public string EncounterId { get; private set; }

        public SaveStatus InspectSave() => store.Load(out _);

        public bool NewStory(bool confirmed, out string error)
        {
            if (!confirmed && InspectSave() != SaveStatus.Missing)
            {
                error = "Confirm before replacing the existing campaign.";
                return false;
            }
            var entry = CampaignProgress.At(Checkpoint.Opening);
            if (!store.TrySave(entry, out error)) return false;
            BeginNarrative(entry);
            return true;
        }

        public bool ContinueStory()
        {
            store.Load(out var progress);
            if (progress == null) return false;
            BeginNarrative(progress);
            return true;
        }

        private void BeginNarrative(CampaignProgress progress)
        {
            progress.TryCheckpoint(out var checkpoint);
            CurrentCheckpoint = checkpoint;
            PowerTier = progress.powerTier;
            EncounterId = progress.nextEncounterId;
            Route = SliceScene.Narrative;
        }

        public void FinishNarrative()
        {
            if (Route == SliceScene.Narrative)
                Route = CurrentCheckpoint == Checkpoint.StageOneComplete ? SliceScene.Menu : SliceScene.Combat;
        }

        public bool RecordEncounterVictory(string encounterId, out string error)
        {
            if (Route != SliceScene.Combat || encounterId != EncounterId || string.IsNullOrEmpty(encounterId))
            {
                error = "The result does not match the active campaign encounter.";
                return false;
            }
            var checkpoint = CurrentCheckpoint == Checkpoint.Opening ? Checkpoint.GrezhEntry : Checkpoint.StageOneComplete;
            var progress = CampaignProgress.At(checkpoint);
            if (!store.TrySave(progress, out error)) return false;
            BeginNarrative(progress);
            return true;
        }

        public bool EnterTraining()
        {
            store.Load(out var progress);
            if (progress == null) return false;
            PowerTier = progress.powerTier;
            Route = SliceScene.Training;
            return true;
        }

        public void ReturnToMenu() => Route = SliceScene.Menu;
    }

    public static class SliceRuntime
    {
        private static CampaignFlow flow;
        public static CampaignFlow Flow => flow ?? (flow = new CampaignFlow(
            new CampaignSaveStore(Application.persistentDataPath)));

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => flow = null;

        internal static void UseFlow(CampaignFlow instance) => flow = instance;

        public static string ScenePath(SliceScene scene)
        {
            const string root = "Assets/_Game/Scenes/";
            switch (scene)
            {
                case SliceScene.Narrative: return root + "Narrative/Narrative.unity";
                case SliceScene.Combat: return root + "Combat/Combat.unity";
                case SliceScene.Training: return root + "Training/Training.unity";
                default: return root + "Menus/MainMenu.unity";
            }
        }

        public static void LoadRoute() => SceneManager.LoadScene(ScenePath(Flow.Route), LoadSceneMode.Single);
    }
}
