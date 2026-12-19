using System;

namespace Penebusan.Combat
{
    public sealed class EnemyCombatController
    {
        private readonly int interval;
        private readonly int guardChance;
        private readonly Random random;
        private readonly Command[] validAttacks = new Command[4];
        private int nextDecision;

        public EnemyCombatController(int decisionIntervalTicks, int guardChancePercent, int seed)
        {
            if (decisionIntervalTicks < 1) throw new ArgumentOutOfRangeException(nameof(decisionIntervalTicks));
            if (guardChancePercent < 0 || guardChancePercent > 100)
                throw new ArgumentOutOfRangeException(nameof(guardChancePercent));
            interval = decisionIntervalTicks;
            guardChance = guardChancePercent;
            random = new Random(seed);
        }

        // Called before Step. Decisions sample positions at a fixed cadence and never read player inputs.
        public void Tick(CombatSimulation simulation, CombatSimulation.Fighter enemy, CombatSimulation.Fighter target)
        {
            if (simulation.Finished || simulation.Tick < nextDecision) return;
            nextDecision = simulation.Tick + interval;
            simulation.Hold(enemy, 0, false, false);
            if (!simulation.CanActNextTick(enemy)) return;

            int count = 0;
            for (int i = (int)Command.Light; i <= (int)Command.Throw; i++)
            {
                var command = (Command)i;
                if (simulation.CanAttackNextTick(enemy, target, command)) validAttacks[count++] = command;
            }

            if (count == 0)
            {
                simulation.Hold(enemy, Math.Sign(target.Position.x - enemy.Position.x), false, false);
                return;
            }

            if (random.Next(100) < guardChance) simulation.Hold(enemy, 0, false, true);
            else simulation.Press(enemy, validAttacks[random.Next(count)]);
        }
    }
}
