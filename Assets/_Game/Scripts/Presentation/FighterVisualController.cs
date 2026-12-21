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
    }
}
