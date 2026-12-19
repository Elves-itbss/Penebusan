using Penebusan.Campaign;
using Penebusan.Presentation;
using UnityEngine;
using UnityEngine.UI;

namespace Penebusan.Narrative
{
    public sealed class NarrativeScreen : MonoBehaviour
    {
        [SerializeField] private StageOneNarrative narrative;
        private StageOneNarrative.Line[] lines;
        private int index;
        private int enteredFrame;
        private Image background;
        private Image portrait;
        private Text speaker;
        private Text dialogue;
        private Text prompt;

        public bool IsConfigured => narrative && narrative.IsConfigured;

        private void Start()
        {
            var view = new SlicePanel(transform);
            background = view.Backdrop(new Color(0.09f, 0.12f, 0.18f));
            if (SliceRuntime.Flow.Route != SliceScene.Narrative || !IsConfigured)
            {
                view.Label("Notice", new Rect(0, 80, 1000, 85), 30).text = "Choose New Story or Continue from the main menu.";
                view.Button("Main Menu", new Rect(0, -50, 420, 58), ReturnToMenu);
                return;
            }

            portrait = view.Picture("Portrait", new Rect(-520, 145, 350, 400), Color.white);
            portrait.preserveAspect = true;
            view.Picture("Dialogue Panel", new Rect(0, -290, 1460, 315), new Color(0.07f, 0.09f, 0.14f, 0.96f));
            speaker = view.Label("Speaker", new Rect(0, -185, 1350, 55), 36);
            dialogue = view.Label("Dialogue", new Rect(0, -285, 1310, 145), 31);
            prompt = view.Label("Advance Hint", new Rect(0, -395, 1350, 50), 22);
            lines = narrative.GetLines(SliceRuntime.Flow.CurrentCheckpoint);
            enteredFrame = Time.frameCount;
            ShowLine();
        }

        private void Update()
        {
            if (lines == null || Time.frameCount <= enteredFrame) return;
            if (Input.GetKeyDown(KeyCode.Escape)) ReturnToMenu();
            else if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) Advance();
        }

        public void Advance()
        {
            if (lines == null) return;
            index++;
            if (index < lines.Length) { ShowLine(); return; }
            lines = null;
            SliceRuntime.Flow.FinishNarrative();
            SliceRuntime.LoadRoute();
        }

        private void ShowLine()
        {
            StageOneNarrative.Line line = lines[index];
            background.sprite = line.background;
            background.color = line.backgroundTint;
            portrait.sprite = line.portrait;
            portrait.color = line.portraitTint;
            speaker.text = line.speaker;
            dialogue.text = line.dialogue;
            prompt.text = $"{index + 1}/{lines.Length}    Space / Click to advance    Esc Main Menu";
        }

        private static void ReturnToMenu()
        {
            SliceRuntime.Flow.ReturnToMenu();
            SliceRuntime.LoadRoute();
        }
    }
}
