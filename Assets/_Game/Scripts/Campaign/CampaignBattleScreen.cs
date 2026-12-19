using Penebusan.Combat;
using Penebusan.Presentation;
using UnityEngine;

namespace Penebusan.Campaign
{
    public sealed class CampaignBattleScreen : MonoBehaviour
    {
        [SerializeField] private GrayboxCombat combat;
        [SerializeField] private bool trainingScene;
        private string encounterId;
        private bool saveAttempted;
        private bool checkpointSaved;

        public bool IsConfigured => combat && combat.IsConfigured;
        public GrayboxCombat Combat => combat;

        private void Start()
        {
            var flow = SliceRuntime.Flow;
            bool training = trainingScene && flow.Route == SliceScene.Training;
            bool story = !trainingScene && flow.Route == SliceScene.Combat;
            if (training || story)
            {
                encounterId = training ? CampaignProgress.Pengikut : flow.EncounterId;
                if (IsConfigured && combat.BeginSceneMatch(encounterId, flow.PowerTier, training, ReturnToMenu,
                    training ? null : (System.Action)AdvanceStory)) return;
                Debug.LogError("Stage 1 battle configuration is incomplete.", this);
            }

            var view = new SlicePanel(transform);
            view.Label("Notice", new Rect(0, 80, 1000, 85), 30).text = "Enter this scene from the main menu.";
            view.Button("Main Menu", new Rect(0, -50, 420, 58), ReturnToMenu);
        }

        private void Update()
        {
            if (!trainingScene && !saveAttempted && WonMatch()) SaveCheckpoint();
        }

        private bool WonMatch() => combat && combat.Match != null && combat.Match.Finished && combat.Match.RafaelWonRound;

        private void SaveCheckpoint()
        {
            saveAttempted = true;
            checkpointSaved = SliceRuntime.Flow.RecordEncounterVictory(encounterId, out var error);
            if (!checkpointSaved) combat.ShowSessionMessage(error + "  Select Continue Story to retry saving.");
        }

        private void AdvanceStory()
        {
            if (!WonMatch()) return;
            if (!checkpointSaved) SaveCheckpoint();
            if (checkpointSaved) SliceRuntime.LoadRoute();
        }

        private static void ReturnToMenu()
        {
            SliceRuntime.Flow.ReturnToMenu();
            SliceRuntime.LoadRoute();
        }
    }
}
