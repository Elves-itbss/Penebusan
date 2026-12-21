using UnityEngine;

using Penebusan.Combat;

namespace Penebusan.Presentation
{
    public sealed class FighterVisualController : MonoBehaviour, IFighterVisualController
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private bool rightFacingFlipX;
        [SerializeField] private Animator animator;
        private static readonly int IsMoving = Animator.StringToHash("IsMoving");
        private static readonly int JumpPoseParameter = Animator.StringToHash("JumpPose");
        private const int TransitionTicks = 5;
        private const float ApexSpeed = 0.35f;
        private const int StanceTransitionTicks = 3;

        private enum JumpPose { Grounded, Takeoff, Ascending, Apex, Descending, Landing }
        private enum ActionPose { None, Crouch, LightAttack, HeavyAttack, Kick, Throw, Guard, Parry, HitReaction, KO, Victory }
        private static readonly int IdleState = Animator.StringToHash("Base Layer.Idle");
        private static readonly int WalkState = Animator.StringToHash("Base Layer.Walk");
        private static readonly int[] ActionStates = System.Array.ConvertAll(
            (ActionPose[])System.Enum.GetValues(typeof(ActionPose)), pose => Animator.StringToHash("Base Layer." + pose));

        private JumpPose jumpPose;
        private bool wasGrounded = true;
        private int poseStartTick;
        private int lastTick = -1;
        private ActionPose actionPose;
        private int actionFrame = -1;
        private ActionPose stance;
        private int stanceChangedTick;
        private bool stanceEntering;

        public bool IsConfigured => spriteRenderer;

        public void SetFacing(int facing)
        {
            if (spriteRenderer)
                spriteRenderer.flipX = (facing < 0) != rightFacingFlipX;
        }

        public void SetMoving(bool isMoving)
        {
            if (animator)
                animator.SetBool(IsMoving, isMoving);
        }

        public void SetJump(bool grounded, float verticalSpeed, bool interrupted, int tick)
        {
            if (!animator) return;

            if (tick < lastTick || tick == 0 || interrupted)
            {
                jumpPose = JumpPose.Grounded;
            }
            else if (grounded)
            {
                if (!wasGrounded)
                {
                    jumpPose = JumpPose.Landing;
                    poseStartTick = tick;
                }
                else if (jumpPose != JumpPose.Landing || tick - poseStartTick >= TransitionTicks)
                    jumpPose = JumpPose.Grounded;
            }
            else if (wasGrounded && verticalSpeed > ApexSpeed)
            {
                jumpPose = JumpPose.Takeoff;
                poseStartTick = tick;
            }
            else if (jumpPose != JumpPose.Takeoff || tick - poseStartTick >= TransitionTicks ||
                     verticalSpeed <= ApexSpeed)
            {
                jumpPose = verticalSpeed > ApexSpeed ? JumpPose.Ascending
                    : verticalSpeed < -ApexSpeed ? JumpPose.Descending
                    : JumpPose.Apex;
            }

            wasGrounded = grounded;
            lastTick = tick;
            animator.SetInteger(JumpPoseParameter, (int)jumpPose);
        }

        public void SetCombatPose(FighterVisualState state)
        {
            if (!animator) return;

            animator.speed = state.Paused ? 0f : 1f;
            if (state.Reset)
            {
                stance = ActionPose.None;
                actionPose = ActionPose.None;
                actionFrame = -1;
                animator.Play(IdleState, 0, 0f);
            }

            if (state.State == FighterState.KO || state.Victor)
            {
                PlayPose(state.State == FighterState.KO ? ActionPose.KO : ActionPose.Victory, -1, 8);
                return;
            }

            switch (state.State)
            {
                case FighterState.Hitstun:
                    stance = ActionPose.None;
                    PlayPose(ActionPose.HitReaction, PhaseFrame(state.HitstunAge, state.HitstunDuration, 4), 4);
                    return;
                case FighterState.Attack:
                    stance = ActionPose.None;
                    ShowAttack(state);
                    return;
                case FighterState.Guard:
                    if (ShowParry(state)) return;
                    break;
            }

            if (ShowStance(state)) return;
            if (actionPose == ActionPose.None) return;

            actionPose = ActionPose.None;
            actionFrame = -1;
            animator.Play(state.Moving ? WalkState : IdleState, 0, 0f);
        }

        private void ShowAttack(FighterVisualState state)
        {
            ActionPose pose;
            int startupFrames;
            int recoveryFrames;
            switch (state.Attack)
            {
                case Command.Light: pose = ActionPose.LightAttack; startupFrames = 2; recoveryFrames = 3; break;
                case Command.Heavy: pose = ActionPose.HeavyAttack; startupFrames = 4; recoveryFrames = 3; break;
                case Command.Kick: pose = ActionPose.Kick; startupFrames = 2; recoveryFrames = 3; break;
                case Command.Throw: pose = ActionPose.Throw; startupFrames = 3; recoveryFrames = 4; break;
                default: return;
            }

            Move move = state.Move;
            int frame = startupFrames;
            if (state.AttackAge < move.startup)
                frame = PhaseFrame(state.AttackAge, move.startup, startupFrames);
            else if (!move.IsActive(state.AttackAge))
                frame += 1 + PhaseFrame(state.AttackAge - move.startup - move.active, move.recovery, recoveryFrames);
            PlayPose(pose, frame, startupFrames + 1 + recoveryFrames);
        }

        private bool ShowParry(FighterVisualState state)
        {
            int successAge = state.Tick - state.LastParrySuccessTick;
            if (state.LastParrySuccessTick >= 0 && successAge < 8 && state.ParryTicksRemaining == 0)
            {
                PlayPose(ActionPose.Parry, 2 + successAge / 2, 6);
                return true;
            }
            if (state.ParryTicksRemaining <= 0) return false;

            int age = CombatSimulation.ParryWindowTicks - state.ParryTicksRemaining;
            PlayPose(ActionPose.Parry, PhaseFrame(age, CombatSimulation.ParryWindowTicks, 2), 6);
            return true;
        }

        private bool ShowStance(FighterVisualState state)
        {
            ActionPose requested = state.State == FighterState.Crouch ? ActionPose.Crouch
                : state.State == FighterState.Guard || state.State == FighterState.Blockstun ? ActionPose.Guard
                : ActionPose.None;
            if (requested != ActionPose.None)
            {
                if (requested != stance || !stanceEntering)
                {
                    stance = requested;
                    stanceChangedTick = state.Tick;
                    stanceEntering = true;
                }
                bool hold = state.State == FighterState.Blockstun || state.Tick - stanceChangedTick >= StanceTransitionTicks;
                PlayPose(stance, hold ? 1 : 0, 3);
                return true;
            }
            if (stance == ActionPose.None) return false;

            if (state.State == FighterState.Idle || state.State == FighterState.Walk)
            {
                if (stanceEntering)
                {
                    stanceEntering = false;
                    stanceChangedTick = state.Tick;
                }
                if (state.Tick - stanceChangedTick < StanceTransitionTicks)
                {
                    PlayPose(stance, 2, 3);
                    return true;
                }
            }
            stance = ActionPose.None;
            return false;
        }

        private static int PhaseFrame(int age, int duration, int frames) =>
            Mathf.Clamp(age * frames / Mathf.Max(1, duration), 0, frames - 1);

        private void PlayPose(ActionPose pose, int frame, int frameCount)
        {
            if (actionPose == pose && actionFrame == frame) return;
            actionPose = pose;
            actionFrame = frame;
            // The authored action states have zero speed. Seek only when the displayed frame changes.
            // Outcomes use ordinary non-looping playback so they finish after the combat clock stops.
            animator.Play(ActionStates[(int)pose], 0, frame < 0 ? 0f : (frame + 0.5f) / frameCount);
        }
    }
}
