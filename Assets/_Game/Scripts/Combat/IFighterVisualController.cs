namespace Penebusan.Combat
{
    public interface IFighterVisualController
    {
        void SetFacing(int facing);
        void SetMoving(bool isMoving);
        void SetJump(bool grounded, float verticalSpeed, bool interrupted, int tick);
        void SetCombatPose(FighterVisualState state);
    }

    public readonly struct FighterVisualState
    {
        public readonly FighterState State;
        public readonly Command Attack;
        public readonly Move Move;
        public readonly int Tick;
        public readonly int AttackAge;
        public readonly int HitstunAge;
        public readonly int HitstunDuration;
        public readonly int ParryTicksRemaining;
        public readonly int LastParrySuccessTick;
        public readonly bool Moving;
        public readonly bool Victor;
        public readonly bool Paused;
        public readonly bool Reset;

        internal FighterVisualState(CombatSimulation.Fighter fighter, int tick, bool victor, bool paused, bool reset)
        {
            State = fighter.State;
            Attack = fighter.attack;
            Move = State == FighterState.Attack ? fighter.CurrentMove : default;
            Tick = tick;
            AttackAge = tick - fighter.actionStart;
            HitstunAge = tick - fighter.hitstunStartTick;
            HitstunDuration = fighter.actionableTick - fighter.hitstunStartTick;
            ParryTicksRemaining = fighter.IsParrying ? fighter.parryUntil - tick : 0;
            LastParrySuccessTick = fighter.lastParrySuccessTick;
            Moving = fighter.MovedWhileWalking;
            Victor = victor;
            Paused = paused;
            Reset = reset;
        }
    }
}
