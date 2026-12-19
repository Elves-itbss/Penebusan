using System;
using UnityEngine;

namespace Penebusan.Combat
{
    public enum Command { Jump, Light, Heavy, Kick, Throw }
    public enum FighterState { Idle, Walk, Crouch, Airborne, Guard, Attack, Hitstun, Blockstun, KO }

    [Serializable]
    public struct Move
    {
        [Min(1)] public int damage;
        [Min(0)] public int startup;
        [Min(1)] public int active;
        [Min(0)] public int recovery;
        [Min(1)] public int stun;
        [Min(0.1f)] public float range;

        public Move(int damage, int startup, int active, int recovery, int stun, float range)
        {
            this.damage = damage;
            this.startup = startup;
            this.active = active;
            this.recovery = recovery;
            this.stun = stun;
            this.range = range;
        }

        public int Duration => startup + active + recovery;
        public bool IsActive(int age) => age >= startup && age < startup + active;
    }

    [CreateAssetMenu(menuName = "Penebusan/Combat/Fighter Definition")]
    public sealed class FighterDefinition : ScriptableObject
    {
        [SerializeField, Min(1)] private int maxHealth = 800;
        [SerializeField, Range(0.2f, 0.89f)] private float width = 0.8f;
        [SerializeField, Min(0.2f)] private float height = 2f;
        [SerializeField, Min(0)] private float walkSpeed = 4f;
        [SerializeField, Min(0)] private float retreatSpeed = 3f;
        [SerializeField, Min(0.1f)] private float jumpSpeed = 6.5f;
        [SerializeField] private Move light = new Move(40, 8, 3, 12, 16, 1.3f);
        [SerializeField] private Move heavy = new Move(90, 18, 4, 24, 22, 1.5f);
        [SerializeField] private Move kick = new Move(60, 12, 4, 18, 18, 1.6f);
        [SerializeField] private Move throwMove = new Move(120, 10, 2, 30, 24, 0.9f);

        public int MaxHealth => maxHealth;
        public float Width => width;
        public float Height => height;
        public float WalkSpeed => walkSpeed;
        public float RetreatSpeed => retreatSpeed;
        public float JumpSpeed => jumpSpeed;

        public Move GetMove(Command command)
        {
            switch (command)
            {
                case Command.Light: return light;
                case Command.Heavy: return heavy;
                case Command.Kick: return kick;
                case Command.Throw: return throwMove;
                default: throw new ArgumentOutOfRangeException(nameof(command));
            }
        }
    }
}
