using System;

namespace Penebusan.Campaign
{
    public enum Checkpoint { Opening, GrezhEntry, StageOneComplete }

    // Save DTO. Exact Stage 1 combinations prevent broken routes or early ability unlocks.
    [Serializable]
    public sealed class CampaignProgress
    {
        public int schemaVersion;
        public string checkpointId;
        public string nextEncounterId;
        public string[] completedEncounters;
        public int powerTier;
        public string[] unlockedAbilities;
        public int entryHp;
        public bool stageOneComplete;

        public const string Pengikut = "stage1-pengikut";
        public const string Grezh = "stage1-grezh";
        public const string Parry = "tangkisan-suci";

        public static CampaignProgress At(Checkpoint checkpoint)
        {
            switch (checkpoint)
            {
                case Checkpoint.Opening: return Build("stage1-opening", Pengikut, Array.Empty<string>(), 0);
                case Checkpoint.GrezhEntry: return Build("stage1-grezh-entry", Grezh, new[] { Pengikut }, 0);
                case Checkpoint.StageOneComplete: return Build("stage1-complete", "", new[] { Pengikut, Grezh }, 1);
                default: throw new ArgumentOutOfRangeException(nameof(checkpoint));
            }
        }

        private static CampaignProgress Build(string checkpoint, string next, string[] completed, int tier) =>
            new CampaignProgress
            {
                schemaVersion = 1, checkpointId = checkpoint, nextEncounterId = next,
                completedEncounters = completed, powerTier = tier,
                unlockedAbilities = tier == 1 ? new[] { Parry } : Array.Empty<string>(),
                entryHp = 800 + 40 * tier, stageOneComplete = tier == 1
            };

        public bool TryCheckpoint(out Checkpoint checkpoint)
        {
            switch (checkpointId)
            {
                case "stage1-opening": checkpoint = Checkpoint.Opening; break;
                case "stage1-grezh-entry": checkpoint = Checkpoint.GrezhEntry; break;
                case "stage1-complete": checkpoint = Checkpoint.StageOneComplete; break;
                default: checkpoint = default; return false;
            }

            var expected = At(checkpoint);
            return schemaVersion == expected.schemaVersion && nextEncounterId == expected.nextEncounterId
                && powerTier == expected.powerTier && entryHp == expected.entryHp
                && stageOneComplete == expected.stageOneComplete
                && Matches(completedEncounters, expected.completedEncounters)
                && Matches(unlockedAbilities, expected.unlockedAbilities);
        }

        private static bool Matches(string[] actual, string[] expected)
        {
            if (actual == null || actual.Length != expected.Length) return false;
            for (int i = 0; i < actual.Length; i++)
                if (actual[i] != expected[i]) return false;
            return true;
        }
    }
}
