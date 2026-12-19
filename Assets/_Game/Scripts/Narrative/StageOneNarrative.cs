using System;
using Penebusan.Campaign;
using UnityEngine;

namespace Penebusan.Narrative
{
    [CreateAssetMenu(menuName = "Penebusan/Narrative/Stage One")]
    public sealed class StageOneNarrative : ScriptableObject
    {
        [Serializable]
        public sealed class Line
        {
            public string speaker;
            [TextArea] public string dialogue;
            public Sprite portrait;
            public Sprite background;
            public Color portraitTint = Color.white;
            public Color backgroundTint = Color.gray;
        }

        [SerializeField] private Line[] opening;
        [SerializeField] private Line[] grezhEntry;
        [SerializeField] private Line[] conclusion;

        public bool IsConfigured => Valid(opening) && Valid(grezhEntry) && Valid(conclusion);

        public Line[] GetLines(Checkpoint checkpoint)
        {
            switch (checkpoint)
            {
                case Checkpoint.GrezhEntry: return grezhEntry;
                case Checkpoint.StageOneComplete: return conclusion;
                default: return opening;
            }
        }

        private static bool Valid(Line[] lines)
        {
            if (lines == null || lines.Length == 0) return false;
            foreach (Line line in lines)
                if (line == null || string.IsNullOrWhiteSpace(line.speaker) || string.IsNullOrWhiteSpace(line.dialogue))
                    return false;
            return true;
        }
    }
}
