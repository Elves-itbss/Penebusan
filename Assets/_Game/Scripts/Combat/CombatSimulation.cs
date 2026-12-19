using UnityEngine;

namespace Penebusan.Combat
{
    public sealed class CombatSimulation
    {
        public const int TickRate = 60;
        public const float TickSeconds = 1f / TickRate;
        public const int BufferTicks = 6;
        public const float HalfArena = 8f;
        private const float Gravity = -9.81f;

        public sealed class Fighter
        {
            internal readonly int[] bufferedUntil = new int[5];
            internal FighterDefinition definition;
            internal float verticalSpeed;
            internal int horizontal;
            internal bool crouch;
            internal bool guard;
            internal bool supported = true;
            internal int actionStart;
            internal int actionableTick;
            internal bool connected;
            internal Command attack;

            public Vector2 Position { get; internal set; }
            public int Facing { get; internal set; }
            public FighterState State { get; internal set; }
            public int Health { get; internal set; }
            public int Energy { get; internal set; }
            public Move CurrentMove => definition.GetMove(attack);
            public Rect Body => new Rect(Position.x - definition.Width / 2f, Position.y,
                definition.Width, definition.Height);
            public Rect Hurtbox => new Rect(Body.x, Body.y, Body.width,
                crouch && supported && State != FighterState.Attack ? Body.height * 0.65f : Body.height);
            public Rect Hitbox
            {
                get
                {
                    float reach = CurrentMove.range;
                    return new Rect(Position.x + (Facing < 0 ? -reach : 0),
                        Position.y + 0.45f, reach, 0.95f);
                }
            }
        }

        public CombatSimulation(FighterDefinition first, FighterDefinition second, float separation = 6f)
        {
            float minimum = (first.Width + second.Width) / 2f;
            float maximum = HalfArena - Mathf.Max(first.Width, second.Width) / 2f;
            float spawn = Mathf.Clamp(separation / 2f, minimum / 2f, maximum);
            First = new Fighter { definition = first, Health = first.MaxHealth,
                Position = new Vector2(-spawn, 0f), Facing = 1 };
            Second = new Fighter { definition = second, Health = second.MaxHealth,
                Position = new Vector2(spawn, 0f), Facing = -1 };
        }

        public Fighter First { get; }
        public Fighter Second { get; }
        public int Tick { get; private set; }
        public Fighter Winner { get; private set; }
        public bool Finished => Winner != null;

        public void Hold(Fighter fighter, int horizontal, bool crouch, bool guard)
        {
            fighter.horizontal = Mathf.Clamp(horizontal, -1, 1);
            fighter.crouch = crouch;
            fighter.guard = guard;
        }

        public void Press(Fighter fighter, Command command)
        {
            fighter.bufferedUntil[(int)command] = Tick + BufferTicks;
        }

        public bool IsActive(Fighter fighter) => fighter.State == FighterState.Attack
            && fighter.CurrentMove.IsActive(Tick - fighter.actionStart);

        public void Step()
        {
            if (Finished) return;

            Tick++;
            Decide(First, Second);
            Decide(Second, First);
            MoveBodies();
            Face(First, Second);
            Face(Second, First);

            // Sample both contacts before applying either hit so trades are symmetric.
            bool firstHit = Contacts(First, Second);
            bool secondHit = Contacts(Second, First);
            if (firstHit && secondHit)
            {
                ApplyHit(First, Second, false);
                ApplyHit(Second, First, false);
            }
            else if (firstHit) ApplyHit(First, Second, Second.State == FighterState.Guard);
            else if (secondHit) ApplyHit(Second, First, First.State == FighterState.Guard);

            if (First.Health == 0) Winner = Second;
            else if (Second.Health == 0) Winner = First;
        }

        private static void Face(Fighter fighter, Fighter other)
        {
            if (fighter.State == FighterState.Attack || fighter.Position.x == other.Position.x) return;
            fighter.Facing = fighter.Position.x < other.Position.x ? 1 : -1;
        }

        private void Decide(Fighter fighter, Fighter other)
        {
            if (fighter.State == FighterState.Attack && Tick - fighter.actionStart < fighter.CurrentMove.Duration)
                return;
            if (Tick < fighter.actionableTick) return;

            fighter.State = FighterState.Idle;
            Face(fighter, other);
            if (fighter.supported && fighter.guard)
            {
                fighter.State = FighterState.Guard;
                return;
            }

            if (fighter.supported && Consume(fighter, Command.Jump))
            {
                fighter.verticalSpeed = fighter.definition.JumpSpeed;
                fighter.supported = false;
            }

            for (int i = (int)Command.Light; i <= (int)Command.Throw; i++)
            {
                var command = (Command)i;
                if (!fighter.supported && command != Command.Kick) continue;
                if (!Consume(fighter, command)) continue;
                fighter.State = FighterState.Attack;
                fighter.actionStart = Tick;
                fighter.attack = command;
                fighter.connected = false;
                return;
            }

            if (!fighter.supported) fighter.State = FighterState.Airborne;
            else if (fighter.crouch) fighter.State = FighterState.Crouch;
            else if (fighter.horizontal != 0) fighter.State = FighterState.Walk;
        }

        private bool Consume(Fighter fighter, Command command)
        {
            int index = (int)command;
            if (fighter.bufferedUntil[index] < Tick) return false;
            fighter.bufferedUntil[index] = 0;
            return true;
        }

        private void MoveBodies()
        {
            Fighter left = First;
            Fighter right = Second;
            if (left.Position.x > right.Position.x ||
                (left.Position.x == right.Position.x && left.Facing < 0))
            {
                left = Second;
                right = First;
            }

            // Horizontal sweep preserves ordering whenever the bodies overlap vertically.
            float leftX = NextX(left);
            float rightX = NextX(right);
            float gap = (left.Body.width + right.Body.width) / 2f;
            if (left.Body.yMin < right.Body.yMax && right.Body.yMin < left.Body.yMax && rightX - leftX < gap)
            {
                // Clamp movement toward the opponent. Stationary fighters are not pushed.
                float leftAdvance = Mathf.Max(0f, leftX - left.Position.x);
                float rightAdvance = Mathf.Max(0f, right.Position.x - rightX);
                float excess = gap - (rightX - leftX);
                float total = leftAdvance + rightAdvance;
                if (total > 0f)
                {
                    leftX -= excess * leftAdvance / total;
                    rightX += excess * rightAdvance / total;
                }
            }
            left.Position = new Vector2(leftX, left.Position.y);
            right.Position = new Vector2(rightX, right.Position.y);

            // Resolve landing from below to above so the upper fighter can stand
            // on the lower body briefly and walk off after an airborne crossover.
            if (left.Position.y <= right.Position.y)
            {
                MoveVertical(left, right);
                MoveVertical(right, left);
            }
            else
            {
                MoveVertical(right, left);
                MoveVertical(left, right);
            }
        }

        private static float NextX(Fighter fighter)
        {
            float x = fighter.Position.x;
            if (fighter.State == FighterState.Walk || fighter.State == FighterState.Airborne)
            {
                float speed = fighter.horizontal == fighter.Facing
                    ? fighter.definition.WalkSpeed : fighter.definition.RetreatSpeed;
                x += fighter.horizontal * speed * TickSeconds;
            }

            return Mathf.Clamp(x, -HalfArena + fighter.Body.width / 2f, HalfArena - fighter.Body.width / 2f);
        }

        private static void MoveVertical(Fighter fighter, Fighter other)
        {
            float y = fighter.Position.y;
            float next = y + fighter.verticalSpeed * TickSeconds;
            float floor = 0f;
            if (fighter.Body.xMin < other.Body.xMax - 0.0001f && other.Body.xMin < fighter.Body.xMax - 0.0001f)
            {
                if (y >= other.Body.yMax - 0.0001f) floor = other.Body.yMax;
                else if (fighter.Body.yMax <= other.Body.yMin && next + fighter.Body.height > other.Body.yMin)
                {
                    next = other.Body.yMin - fighter.Body.height;
                    fighter.verticalSpeed = 0f;
                }
            }

            fighter.supported = next <= floor;
            fighter.Position = new Vector2(fighter.Position.x, Mathf.Max(floor, next));
            fighter.verticalSpeed = fighter.supported ? 0f : fighter.verticalSpeed + Gravity * TickSeconds;
        }

        private bool Contacts(Fighter attacker, Fighter defender)
        {
            if (!IsActive(attacker) || attacker.connected) return false;
            if (attacker.attack == Command.Throw && (!attacker.supported || !defender.supported)) return false;

            float distance = (defender.Position.x - attacker.Position.x) * attacker.Facing;
            return distance >= 0f && distance <= attacker.CurrentMove.range
                && attacker.Hitbox.Overlaps(defender.Hurtbox);
        }

        private void ApplyHit(Fighter attacker, Fighter defender, bool guarding)
        {
            attacker.connected = true;
            Move move = attacker.CurrentMove;
            bool blocked = guarding && attacker.attack != Command.Throw;
            int damage = blocked ? Mathf.Max(1, Mathf.RoundToInt(move.damage * 0.1f)) : move.damage;
            defender.Health = Mathf.Max(0, defender.Health - damage);
            if (!blocked)
            {
                attacker.Energy = Mathf.Min(100, attacker.Energy + 10);
                defender.Energy = Mathf.Min(100, defender.Energy + 5);
            }
            defender.actionableTick = Tick + (blocked ? 10 : move.stun) + 1;
            defender.State = defender.Health == 0 ? FighterState.KO
                : blocked ? FighterState.Blockstun : FighterState.Hitstun;
        }
    }
}
