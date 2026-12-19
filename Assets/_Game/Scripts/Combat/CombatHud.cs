using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Penebusan.Combat
{
    [RequireComponent(typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster))]
    public sealed class CombatHud : MonoBehaviour
    {
        private Text fighters;
        private Text round;
        private Text status;
        private Text retak;
        private Button pause;
        private Button next;
        private Button practice;
        private Button retryButton;
        private Button pengikutButton;
        private Button grezhButton;
        private Button advanceButton;
        private bool sessionControls;
        private Font font;

        public void Bind(Action togglePause, Action retry, Action nextRound, Action startPractice,
            Action pengikut, Action grezh)
        {
            GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            if (!EventSystem.current)
            {
                var events = new GameObject("Combat UI Input", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }

            var top = Panel("Combat Status", true, 1320, 155);
            fighters = Label(top, "Fighters", 20, -10, 1280, 38, 28);
            round = Label(top, "Round", 20, -48, 1280, 34, 24);
            retak = Label(top, "Retak Guard", 20, -82, 1280, 30, 22);
            status = Label(top, "Result", 20, -112, 1280, 32, 23);

            var controls = Panel("Combat Controls", false, 1120, 104);
            pengikutButton = AddButton(controls, "1 Pengikut", 12, 146, pengikut);
            grezhButton = AddButton(controls, "2 Grezh", 170, 146, grezh);
            pause = AddButton(controls, "Esc Pause", 328, 146, togglePause);
            retryButton = AddButton(controls, "R Retry", 486, 146, retry);
            next = AddButton(controls, "Next Round", 644, 146, nextRound);
            practice = AddButton(controls, "P Parry Practice", 802, 300, startPractice);
            Label(controls, "Move List", 12, -54, 1080, 38, 22).text =
                "A/D Move   W Jump   S Crouch   J Light   K Heavy   L Kick   I Throw   U Guard / Parry (unlocked)";
        }

        public void SetSessionActions(Action back, Action advance)
        {
            sessionControls = true;
            var controls = (RectTransform)pengikutButton.transform.parent;
            pengikutButton.gameObject.SetActive(false);
            grezhButton.gameObject.SetActive(false);
            practice.gameObject.SetActive(false);
            AddButton(controls, "Main Menu", 12, 146, back);
            if (advance != null) advanceButton = AddButton(controls, "Continue Story", 802, 300, advance);
        }

        public void ShowSessionMessage(string message) => status.text = message;

        public void Show(EncounterMatch match, StageOneProgression progression)
        {
            var a = match.Simulation.First;
            var b = match.Simulation.Second;
            fighters.text = $"Rafael  HP {a.Health}/{a.MaxHealth}  HE {a.Energy}/100    |    " +
                $"{match.Encounter.OpponentName}  HP {b.Health}/{b.MaxHealth}  HE {b.Energy}/100";
            int seconds = Mathf.CeilToInt(match.RemainingTicks / (float)CombatSimulation.TickRate);
            round.text = match.IsTraining ? $"Training   Unlimited HP   Tier {progression.Tier}" :
                $"Round {match.RoundNumber}   {seconds / 60:00}:{seconds % 60:00}   " +
                $"Wins {match.RafaelWins}–{match.OpponentWins} (first to {match.RequiredWins})   " +
                (match.IsPractice ? "Practice   " : "") + $"Tier {progression.Tier}";
            retak.text = match.Encounter.HasRetakGuard
                ? $"Retak Guard: {a.RetakStacks}   " + (a.GuardBroken ? "GUARD BROKEN" : a.RetakStacks >= 3 ? "WARNING" : "")
                : "";
            int remaining = Mathf.Max(0, a.RetakExpiresAt - match.Simulation.Tick);
            if (a.RetakStacks > 0) retak.text += $"   Expires in {remaining} ticks";
            retak.color = a.RetakStacks >= 3 || a.GuardBroken ? new Color(1f, 0.7f, 0.25f) : Color.white;
            if (match.Result != RoundEnd.None)
            {
                string result = match.Finished ? "Encounter" : "Round";
                bool unlocked = match.Finished && match.RafaelWonRound && match.Encounter.UnlocksTangkisanSuci
                    && !match.IsPractice;
                status.text = $"{result} {(match.RafaelWonRound ? "victory" : "defeat")} — {match.Result}" +
                    (unlocked ? "   Tangkisan Suci available" : "");
            }
            else status.text = match.Paused ? "Paused" : a.IsParrying ? "Tangkisan Suci active" :
                $"{a.State} / {b.State}";
            pause.interactable = match.Result == RoundEnd.None;
            pause.GetComponentInChildren<Text>().text = match.Paused ? "Esc Resume" : "Esc Pause";
            next.interactable = !match.Finished && match.Result != RoundEnd.None;
            practice.interactable = progression.CanPractice;
            retryButton.interactable = !sessionControls || !match.Finished || !match.RafaelWonRound;
            if (advanceButton) advanceButton.interactable = match.Finished && match.RafaelWonRound;
        }

        private RectTransform Panel(string title, bool top, float width, float height)
        {
            var panel = new GameObject(title, typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)panel.transform;
            rect.SetParent(transform, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, top ? 1f : 0f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(0f, top ? -16f : 16f);
            var image = panel.GetComponent<Image>();
            image.color = new Color(0.06f, 0.08f, 0.13f, 0.92f);
            image.raycastTarget = false;
            return rect;
        }

        private Text Label(RectTransform parent, string title, float x, float y, float width, float height,
            int size)
        {
            var label = new GameObject(title, typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            Place(label.rectTransform, parent, x, y, width, height);
            label.font = font;
            label.fontSize = size;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleLeft;
            label.raycastTarget = false;
            return label;
        }

        private Button AddButton(RectTransform parent, string title, float x, float width, Action onClick)
        {
            var item = new GameObject(title, typeof(RectTransform), typeof(Image), typeof(Button));
            Place((RectTransform)item.transform, parent, x, -10, width, 40);
            var button = item.GetComponent<Button>();
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var label = Label((RectTransform)item.transform, "Label", 0, 0, width, 40, 21);
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color(0.08f, 0.12f, 0.18f);
            label.text = title;
            button.onClick.AddListener(() => onClick());
            return button;
        }

        private static void Place(RectTransform rect, RectTransform parent, float x, float y,
            float width, float height)
        {
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }
    }
}
