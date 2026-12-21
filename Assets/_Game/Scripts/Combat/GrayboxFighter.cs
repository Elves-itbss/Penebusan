using UnityEngine;

namespace Penebusan.Combat
{
    public sealed class GrayboxFighter : MonoBehaviour
    {
        [SerializeField] private FighterDefinition definition;
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private SpriteRenderer facingMarker;
        [SerializeField] private SpriteRenderer hitbox;
        [SerializeField] private MonoBehaviour visualController;
        private CombatSimulation visualSimulation;
        public FighterDefinition Definition => definition;
        public bool IsConfigured => definition && body && facingMarker && hitbox;

        public void Show(CombatSimulation simulation, CombatSimulation.Fighter fighter,
            bool victor = false, bool paused = false)
        {
            transform.position = fighter.Position;
            if (visualController is IFighterVisualController visual)
            {
                bool reset = visualSimulation != simulation;
                visualSimulation = simulation;
                visual.SetFacing(fighter.Facing);
                visual.SetMoving(!simulation.Finished && !victor && fighter.MovedWhileWalking);
                bool interrupted = simulation.Finished || victor || reset ||
                    (fighter.State != FighterState.Idle && fighter.State != FighterState.Walk &&
                     fighter.State != FighterState.Airborne);
                visual.SetJump(fighter.supported, fighter.verticalSpeed, interrupted, simulation.Tick);
                visual.SetCombatPose(new FighterVisualState(fighter, simulation.Tick, victor, paused, reset));
            }
            Rect hurtbox = fighter.Hurtbox;
            body.transform.localPosition = new Vector3(0f, hurtbox.height / 2f, 0f);
            body.transform.localScale = new Vector3(hurtbox.width, hurtbox.height, 1f);
            facingMarker.transform.localPosition = new Vector3(
                fighter.Facing * hurtbox.width * 0.32f, hurtbox.height * 0.75f, 0f);

            body.color = fighter.State == FighterState.KO ? Color.gray
                : fighter.State == FighterState.Guard || fighter.State == FighterState.Blockstun ? Color.cyan
                : fighter.State == FighterState.Hitstun ? Color.red
                : Color.white;
            hitbox.enabled = simulation.IsActive(fighter);
            if (!hitbox.enabled) return;

            Rect box = fighter.Hitbox;
            hitbox.transform.localPosition = (Vector3)(box.center - fighter.Position);
            hitbox.transform.localScale = new Vector3(box.width, box.height, 1f);
        }
    }
}
