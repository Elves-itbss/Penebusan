using UnityEngine;

namespace Penebusan.Combat
{
    [CreateAssetMenu(menuName = "Penebusan/Combat/Encounter")]
    public sealed class EncounterDefinition : ScriptableObject
    {
        [SerializeField] private string encounterId;
        [SerializeField] private string opponentName;
        [SerializeField] private GrayboxFighter opponentPrefab;
        [SerializeField] private FighterDefinition rafael;
        [SerializeField, Min(0)] private int initialAbilityTier;
        [SerializeField, Min(1)] private int decisionIntervalTicks = 36;
        [SerializeField, Range(0, 100)] private int guardChancePercent = 15;
        [SerializeField] private int seed = 1;
        [SerializeField] private bool retakGuard;
        [SerializeField, Min(1)] private int roundSeconds = 150;
        [SerializeField, Range(1, 2)] private int winsRequired = 1;
        [SerializeField] private bool unlocksTangkisanSuci;

        public string EncounterId => encounterId;
        public string OpponentName => opponentName;
        public GrayboxFighter OpponentPrefab => opponentPrefab;
        public FighterDefinition Rafael => rafael;
        public int InitialAbilityTier => initialAbilityTier;
        public int DecisionIntervalTicks => decisionIntervalTicks;
        public bool HasRetakGuard => retakGuard;
        public int RoundSeconds => roundSeconds;
        public int WinsRequired => winsRequired;
        public bool UnlocksTangkisanSuci => unlocksTangkisanSuci;
        public bool IsConfigured => !string.IsNullOrWhiteSpace(encounterId) && rafael
            && opponentPrefab && opponentPrefab.IsConfigured && initialAbilityTier == 0
            && decisionIntervalTicks > 0 && roundSeconds > 0 && winsRequired >= 1 && winsRequired <= 2;

        public CombatSimulation CreateSimulation(int rafaelTier = 0, bool unlimitedHealth = false) =>
            new CombatSimulation(rafael, opponentPrefab.Definition, retakGuard: retakGuard,
                rafaelTier: rafaelTier, unlimitedHealth: unlimitedHealth);

        public EnemyCombatController CreateController() =>
            new EnemyCombatController(decisionIntervalTicks, guardChancePercent, seed);
    }
}
