using Penebusan.Campaign;
using Penebusan.Persistence;
using UnityEngine;
using UnityEngine.UI;

namespace Penebusan.Presentation
{
    public sealed class MainMenuScreen : MonoBehaviour
    {
        private const string FullscreenKey = "penebusan.fullscreen";
        private SlicePanel panel;
        private Text title;
        private Text status;
        private Button[] actions;
        private Button confirm;
        private Button fullscreen;
        private Button back;

        private static CampaignFlow Flow => SliceRuntime.Flow;

        private void Start()
        {
            Flow.ReturnToMenu();
            if (PlayerPrefs.HasKey(FullscreenKey)) Screen.fullScreen = PlayerPrefs.GetInt(FullscreenKey) != 0;
            panel = new SlicePanel(transform);
            panel.Backdrop(new Color(0.075f, 0.09f, 0.14f));
            title = panel.Label("Title", new Rect(0, 285, 1000, 90), 62);
            status = panel.Label("Status", new Rect(0, -270, 1100, 80), 28);
            var newStory = panel.Button("New Story", Row(0), ConfirmNewStory);
            var resume = panel.Button("Continue", Row(1), ContinueStory);
            var training = panel.Button("Training", Row(2), EnterTraining);
            var settings = panel.Button("Settings", Row(3), OpenSettings);
            var exit = panel.Button("Exit", Row(4), Application.Quit);
            actions = new[] { newStory, resume, training, settings, exit };
            confirm = panel.Button("Replace Campaign", Row(0), () => StartStory(true));
            fullscreen = panel.Button("Toggle Fullscreen", Row(0), ToggleFullscreen);
            back = panel.Button("Back", Row(1), OpenMenu);
            OpenMenu();
        }

        private static Rect Row(int index) => new Rect(0, 165 - 75 * index, 420, 58);

        private void OpenMenu()
        {
            title.text = "PENEBUSAN";
            foreach (Button action in actions) action.gameObject.SetActive(true);
            confirm.gameObject.SetActive(false);
            fullscreen.gameObject.SetActive(false);
            back.gameObject.SetActive(false);
            var stats = Flow.InspectSave();
            bool canResume = stats == SaveStatus.Valid || stats == SaveStatus.RecoveredBackup;
            actions[1].interactable = actions[2].interactable = canResume;
            status.text = stats == SaveStatus.RecoveredBackup ? "Continue and Training can use the recovered backup." :
                stats == SaveStatus.Invalid ? "No valid checkpoint. Start a new campaign to replace the damaged save." :
                stats == SaveStatus.Unavailable ? "Save location unavailable." : "";
        }

        private void ConfirmNewStory()
        {
            if (Flow.InspectSave() == SaveStatus.Missing) { StartStory(false); return; }
            foreach (Button action in actions) action.gameObject.SetActive(false);
            title.text = "Start a new story?";
            status.text = "This replaces your current campaign checkpoint.";
            confirm.gameObject.SetActive(true);
            back.gameObject.SetActive(true);
        }

        private void StartStory(bool confirmed)
        {
            if (Flow.NewStory(confirmed, out var error)) SliceRuntime.LoadRoute();
            else status.text = error;
        }

        private void ContinueStory()
        {
            if (Flow.ContinueStory()) SliceRuntime.LoadRoute();
            else OpenMenu();
        }

        private void EnterTraining()
        {
            if (Flow.EnterTraining()) SliceRuntime.LoadRoute();
            else OpenMenu();
        }

        private void OpenSettings()
        {
            foreach (Button action in actions) action.gameObject.SetActive(false);
            title.text = "Settings";
            fullscreen.gameObject.SetActive(true);
            back.gameObject.SetActive(true);
            status.text = Screen.fullScreen ? "Display mode: Fullscreen" : "Display mode: Windowed";
        }

        private void ToggleFullscreen()
        {
            bool next = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 0;
            Screen.fullScreen = next;
            PlayerPrefs.SetInt(FullscreenKey, next ? 1 : 0);
            PlayerPrefs.Save();
            status.text = next ? "Display mode: Fullscreen" : "Display mode: Windowed";
        }
    }
}
