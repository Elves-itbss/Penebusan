using System;

namespace Penebusan.Combat
{
    public enum RoundEnd { None, Knockout, Timeout }

    public sealed class StageOneProgression
    {
        public StageOneProgression(int tier = 0)
        {
            if (tier < 0 || tier > 1) throw new ArgumentOutOfRangeException(nameof(tier));
            Tier = tier;
        }

        public int Tier { get; private set; }
        public bool CanPractice => Tier >= 1;

        internal void RecordVictory(EncounterDefinition encounter)
        {
            if (encounter.UnlocksTangkisanSuci) Tier = 1;
        }
    }

    public sealed class EncounterMatch
    {
        private readonly StageOneProgression progression;
        private EnemyCombatController enemy;

        public EncounterMatch(EncounterDefinition encounter, StageOneProgression progression, bool practice = false,
            bool training = false)
        {
            if (practice && !progression.CanPractice)
                throw new InvalidOperationException("Win the Grezh encounter to unlock practice.");
            Encounter = encounter;
            this.progression = progression;
            IsPractice = practice;
            IsTraining = training;
            StartRound();
        }

        public EncounterDefinition Encounter { get; }
        public CombatSimulation Simulation { get; private set; }
        public bool IsPractice { get; }
        public bool IsTraining { get; }
        public bool Paused { get; private set; }
        public int RafaelWins { get; private set; }
        public int OpponentWins { get; private set; }
        public int RequiredWins => IsPractice ? 1 : Encounter.WinsRequired;
        public int RoundNumber => RafaelWins + OpponentWins + (Result == RoundEnd.None ? 1 : 0);
        public int RemainingTicks => Math.Max(0, Encounter.RoundSeconds * CombatSimulation.TickRate - Simulation.Tick);
        public RoundEnd Result { get; private set; }
        public bool RafaelWonRound { get; private set; }
        public bool Finished => RafaelWins == RequiredWins || OpponentWins == RequiredWins;
        public bool IsRunning => !Paused && Result == RoundEnd.None;

        public void TogglePause()
        {
            if (Result == RoundEnd.None) Paused = !Paused;
        }

        public void Retry()
        {
            RafaelWins = OpponentWins = 0;
            StartRound();
        }

        public void NextRound()
        {
            if (!Finished && Result != RoundEnd.None) StartRound();
        }

        public void Step()
        {
            if (!IsRunning) return;
            enemy.Tick(Simulation, Simulation.Second, Simulation.First);
            Simulation.Step();
            if (Simulation.Finished)
                CompleteRound(RoundEnd.Knockout, Simulation.Winner == Simulation.First);
            else if (!IsTraining && RemainingTicks == 0)
            {
                var a = Simulation.First;
                var b = Simulation.Second;
                CompleteRound(RoundEnd.Timeout, (long)a.Health * b.MaxHealth > (long)b.Health * a.MaxHealth);
            }
        }

        private void CompleteRound(RoundEnd result, bool rafaelWins)
        {
            Result = result;
            RafaelWonRound = rafaelWins;
            if (rafaelWins) RafaelWins++;
            else OpponentWins++;
            if (Finished && rafaelWins && !IsPractice) progression.RecordVictory(Encounter);
        }

        private void StartRound()
        {
            Simulation = Encounter.CreateSimulation(progression.Tier, unlimitedHealth: IsTraining);
            enemy = Encounter.CreateController();
            Result = RoundEnd.None;
            RafaelWonRound = false;
            Paused = false;
        }
    }
}
