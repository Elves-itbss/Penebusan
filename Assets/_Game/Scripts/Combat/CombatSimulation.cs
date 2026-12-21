using UnityEngine;

namespace Penebusan.Combat
{
    public sealed class CombatSimulation
    {
        public const int TickRate = 60;
        public const float TickSeconds = 1f / TickRate;
        public const int BufferTicks = 6;
        public const int ParryWindowTicks = 8;
        public const float HalfArena = 8f;
        private const float Gravity = -9.81f;
        public const int RetakDuration = 180;
        private readonly bool retakGuard;
        private readonly bool awardEnergy;
        private readonly bool unlimitedHealth;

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
            internal int hitstunStartTick;
            internal int lastParrySuccessTick = -1;
            internal bool connected;
            internal Command attack;
            internal bool guardPressed;
            internal bool guardPressLatched;
            internal int parryUntil;

            public Vector2 Position { get; internal set; }
            public int Facing { get; internal set; }
            public FighterState State { get; internal set; }
            internal bool MovedWhileWalking { get; set; }
            public int Health { get; internal set; }
            public int MaxHealth { get; internal set; }
            public bool CanParry { get; internal set; }
            public bool IsParrying { get; internal set; }
            public int Energy { get; internal set; }
            public int RetakStacks { get; internal set; }
            public int RetakExpiresAt { get; internal set; }
            public bool GuardBroken { get; internal set; }
            public Move CurrentMove => definition.GetMove(attack);
            public Rect Body => new Rect(Position.x - definition.Width / 2f, Position.y,
                definition.Width, definition.Height);
            public Rect Hurtbox => new Rect(Body.x, Body.y, Body.width,
                crouch && supported && State != FighterState.Attack ? Body.height * 0.65f : Body.height);
            public Rect Hitbox => AttackBounds(CurrentMove, Facing);
            internal Rect AttackBounds(Move move, int facing) => new Rect(
                Position.x + (facing < 0 ? -move.range : 0), Position.y + 0.45f, move.range, 0.95f);
        }

        public CombatSimulation(FighterDefinition first, FighterDefinition second, float separation = 6f,
            bool retakGuard = false, bool awardEnergy = true, int rafaelTier = 0, bool unlimitedHealth = false)
        {
            this.retakGuard = retakGuard;
            this.awardEnergy = awardEnergy;
            this.unlimitedHealth = unlimitedHealth;
            float minimum = (first.Width + second.Width) / 2f;
            float maximum = HalfArena - Mathf.Max(first.Width, second.Width) / 2f;
            float spawn = Mathf.Clamp(separation / 2f, minimum / 2f, maximum);
            int firstHealth = first.MaxHealth + 40 * rafaelTier;
            First = new Fighter { definition = first, Health = firstHealth, MaxHealth = firstHealth,
                CanParry = rafaelTier >= 1,
                Position = new Vector2(-spawn, 0f), Facing = 1 };
            Second = new Fighter { definition = second, Health = second.MaxHealth, MaxHealth = second.MaxHealth,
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
            if (!guard) fighter.guardPressLatched = false;
        }

        public void Press(Fighter fighter, Command command)
        {
            fighter.bufferedUntil[(int)command] = Tick + BufferTicks;
        }

        public void PressGuard(Fighter fighter)
        {
            if (fighter.guardPressLatched) return;
            fighter.guardPressLatched = true;
            fighter.guardPressed = true;
        }

        public bool IsActive(Fighter fighter) => fighter.State == FighterState.Attack
            && fighter.CurrentMove.IsActive(Tick - fighter.actionStart);

        internal bool CanActNextTick(Fighter fighter) => !Finished && fighter.State != FighterState.KO
            && CanAct(fighter, Tick + 1);

        internal bool CanAttackNextTick(Fighter attacker, Fighter defender, Command command)
        {
            if (!CanActNextTick(attacker) || (!attacker.supported && command != Command.Kick)) return false;
            int facing = attacker.Position.x == defender.Position.x ? attacker.Facing
                : attacker.Position.x < defender.Position.x ? 1 : -1;
            return InRange(attacker, defender, command, facing);
        }

        public void Step()
        {
            if (Finished) return;

            Tick++;
            if (First.RetakStacks > 0 && Tick >= First.RetakExpiresAt)
                First.RetakStacks = 0;
            Decide(First, Second);
            Decide(Second, First);
            First.guardPressed = Second.guardPressed = false;
            float firstX = First.Position.x;
            float secondX = Second.Position.x;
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

            First.MovedWhileWalking = IsGroundedWalk(First, firstX);
            Second.MovedWhileWalking = IsGroundedWalk(Second, secondX);
        }

        private static bool IsGroundedWalk(Fighter fighter, float previousX) =>
            fighter.State == FighterState.Walk && fighter.supported &&
            Mathf.Abs(fighter.Position.x - previousX) > 0.0001f;

        private static void Face(Fighter fighter, Fighter other)
        {
            if (fighter.State == FighterState.Attack || fighter.Position.x == other.Position.x) return;
            fighter.Facing = fighter.Position.x < other.Position.x ? 1 : -1;
        }

        private static bool CanAct(Fighter fighter, int tick) => tick >= fighter.actionableTick
            && (fighter.State != FighterState.Attack || tick - fighter.actionStart >= fighter.CurrentMove.Duration);

        private void Decide(Fighter fighter, Fighter other)
        {
            if (!CanAct(fighter, Tick)) return;

            fighter.GuardBroken = false;
            fighter.State = FighterState.Idle;
            Face(fighter, other);
            if (fighter.supported && fighter.guard)
            {
                if (fighter.CanParry && fighter.guardPressed) fighter.parryUntil = Tick + ParryWindowTicks;
                fighter.IsParrying = Tick < fighter.parryUntil;
                fighter.State = FighterState.Guard;
                return;
            }

            fighter.IsParrying = false;
            fighter.parryUntil = 0;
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
            return InRange(attacker, defender, attacker.attack, attacker.Facing);
        }

        private static bool InRange(Fighter attacker, Fighter defender, Command command, int facing)
        {
            if (command == Command.Throw && (!attacker.supported || !defender.supported)) return false;
            Move move = attacker.definition.GetMove(command);
            float distance = (defender.Position.x - attacker.Position.x) * facing;
            return distance >= 0f && distance <= move.range
                && attacker.AttackBounds(move, facing).Overlaps(defender.Hurtbox);
        }

        private void ApplyHit(Fighter attacker, Fighter defender, bool guarding)
        {
            attacker.connected = true;
            Move move = attacker.CurrentMove;
            if (guarding && defender.IsParrying && attacker.attack != Command.Throw)
            {
                defender.lastParrySuccessTick = Tick;
                defender.IsParrying = false;
                defender.parryUntil = 0;
                attacker.actionableTick = Tick + 31;
                attacker.hitstunStartTick = Tick;
                attacker.State = FighterState.Hitstun;
                return;
            }
            bool blocked = guarding && attacker.attack != Command.Throw;
            bool appliesRetak = retakGuard && attacker == Second;
            int priorStacks = appliesRetak ? defender.RetakStacks : 0;
            int damage = blocked ? Mathf.Max(1, Mathf.RoundToInt(move.damage * (priorStacks + 1) / 10f)) : move.damage;
            if (!unlimitedHealth) defender.Health = Mathf.Max(0, defender.Health - damage);
            if (awardEnergy && !blocked)
            {
                attacker.Energy = Mathf.Min(100, attacker.Energy + 10);
                defender.Energy = Mathf.Min(100, defender.Energy + 5);
            }
            bool fifthHit = appliesRetak && priorStacks == 4;
            if (appliesRetak)
            {
                defender.RetakStacks = fifthHit ? 0 : priorStacks + 1;
                defender.RetakExpiresAt = fifthHit ? 0 : Tick + RetakDuration;
            }
            defender.GuardBroken = fifthHit && blocked;
            defender.IsParrying = false;
            defender.parryUntil = 0;
            defender.actionableTick = Tick + (fifthHit ? 40 : blocked ? 10 : move.stun) + 1;
            defender.State = defender.Health == 0 ? FighterState.KO
                : blocked && !fifthHit ? FighterState.Blockstun : FighterState.Hitstun;
            if (defender.State == FighterState.Hitstun) defender.hitstunStartTick = Tick;
        }
    }
}
