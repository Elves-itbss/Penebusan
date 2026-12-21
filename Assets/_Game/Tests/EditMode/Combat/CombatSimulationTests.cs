using NUnit.Framework;
using Penebusan.Combat;
using UnityEditor;
using UnityEngine;

namespace Penebusan.Tests.Combat
{
    public sealed class CombatSimulationTests
    {
        private FighterDefinition definition;

        [SetUp]
        public void SetUp() => definition = ScriptableObject.CreateInstance<FighterDefinition>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(definition);

        private static void Advance(CombatSimulation simulation, int ticks)
        {
            for (int i = 0; i < ticks; i++) simulation.Step();
        }

        [Test]
        public void MovementUsesApproachAndRetreatSpeedsAtSixtyHz()
        {
            var sim = new CombatSimulation(definition, definition, 12f);
            sim.Hold(sim.First, 1, false, false);
            Advance(sim, 60);
            Assert.That(sim.First.Position.x, Is.EqualTo(-2f).Within(0.001f));
            sim.Hold(sim.First, -1, false, false);
            Advance(sim, 60);
            Assert.That(sim.First.Position.x, Is.EqualTo(-5f).Within(0.001f));
        }

        [Test]
        public void JumpCrossesOnlyAboveBodyAndUpdatesFacing()
        {
            var sim = new CombatSimulation(definition, definition, 1.9f);
            sim.Hold(sim.First, 1, false, false);
            sim.Press(sim.First, Command.Jump);
            // Allow time to cross, step off the opposing body, and fall to floor level.
            for (int i = 0; i < 120; i++)
            {
                sim.Step();
                Rect a = sim.First.Body;
                Rect b = sim.Second.Body;
                Assert.That(Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin) <= 0.001f
                    || Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin) <= 0.001f);
            }
            Assert.That(sim.First.Position.x, Is.GreaterThan(sim.Second.Position.x));
            Assert.That(sim.First.Facing, Is.EqualTo(-1));
            Assert.That(sim.First.Position.y, Is.Zero);
        }

        [Test]
        public void CrouchChangesStateAndHurtbox()
        {
            var sim = new CombatSimulation(definition, definition);
            sim.Hold(sim.First, 1, true, false);
            sim.Step();
            Assert.That(sim.First.State, Is.EqualTo(FighterState.Crouch));
            Assert.That(sim.First.Position.x, Is.EqualTo(-3));
            Assert.That(sim.First.Hurtbox.height, Is.LessThan(sim.First.Body.height));
        }

        [TestCase(Command.Light, 8, 3, 12, 40, 16)]
        [TestCase(Command.Heavy, 18, 4, 24, 60, 22)]
        [TestCase(Command.Kick, 12, 4, 18, 60, 18)]
        [TestCase(Command.Throw, 10, 2, 30, 120, 24)]
        public void MovePhasesAndDamageAreExactAndHitOnlyOnce(
            Command command, int startup, int active, int recovery, int damage, int stun)
        {
            var rafael = AssetDatabase.LoadAssetAtPath<FighterDefinition>(
                "Assets/_Game/Data/Fighters/FD_GrayboxFighter.asset");
            Assert.That(rafael, Is.Not.Null);
            var sim = new CombatSimulation(rafael, definition, 0.85f);
            sim.Press(sim.First, command);
            Advance(sim, startup);
            Assert.That(sim.Second.Health, Is.EqualTo(800));
            sim.Step();
            Assert.That(sim.IsActive(sim.First), Is.True);
            Assert.That(sim.Second.Health, Is.EqualTo(800 - damage));
            Assert.That(sim.Second.State, Is.EqualTo(FighterState.Hitstun));
            Advance(sim, active - 1);
            Assert.That(sim.IsActive(sim.First), Is.True);
            sim.Step();
            Assert.That(sim.IsActive(sim.First), Is.False);
            Advance(sim, stun - active);
            Assert.That(sim.Second.State, Is.EqualTo(FighterState.Hitstun));
            sim.Step();
            Assert.That(sim.Second.State, Is.EqualTo(FighterState.Idle));
            Advance(sim, startup + active + recovery + 1 - sim.Tick);
            Assert.That(sim.First.State, Is.EqualTo(FighterState.Idle));
            Assert.That(sim.Second.Health, Is.EqualTo(800 - damage));
        }

        [Test]
        public void GuardChipsAndThrowBypassesIt()
        {
            var sim = new CombatSimulation(definition, definition, 0.85f);
            sim.Hold(sim.Second, 0, false, true);
            sim.Press(sim.First, Command.Light);
            Advance(sim, 9);
            Assert.That(sim.Second.Health, Is.EqualTo(796));
            Assert.That(sim.Second.State, Is.EqualTo(FighterState.Blockstun));
            Assert.That(sim.First.Energy, Is.Zero);
            Advance(sim, 10);
            Assert.That(sim.Second.State, Is.EqualTo(FighterState.Blockstun));
            sim.Step();
            Assert.That(sim.Second.State, Is.EqualTo(FighterState.Guard));
            Advance(sim, 4);
            sim.Press(sim.First, Command.Throw);
            Advance(sim, 11);
            Assert.That(sim.Second.Health, Is.EqualTo(676));
            Assert.That(sim.Second.State, Is.EqualTo(FighterState.Hitstun));
            Assert.That(sim.First.Energy, Is.EqualTo(10));
        }

        [TestCase(17, FighterState.Idle)]
        [TestCase(18, FighterState.Attack)]
        public void BufferExpiresAfterSixTicks(int pressedAt, FighterState expected)
        {
            var sim = new CombatSimulation(definition, definition);
            sim.Press(sim.First, Command.Light);
            Advance(sim, pressedAt);
            sim.Press(sim.First, Command.Light);
            Advance(sim, 24 - sim.Tick);
            Assert.That(sim.First.State, Is.EqualTo(expected));
            Assert.That(sim.Second.Health, Is.EqualTo(800));
        }

        [Test]
        public void BoundariesAndSolidBodiesClampMovement()
        {
            var sim = new CombatSimulation(definition, definition, 2f);
            sim.Hold(sim.First, 1, false, false);
            Advance(sim, 90);
            Assert.That(sim.First.Body.xMax, Is.EqualTo(sim.Second.Body.xMin).Within(0.001f));
            Assert.That(sim.Second.Position.x, Is.EqualTo(1));
            sim.Hold(sim.First, -1, false, false);
            sim.Hold(sim.Second, 1, false, false);
            Advance(sim, 240);
            Assert.That(sim.First.Body.xMin, Is.EqualTo(-8).Within(0.001f));
            Assert.That(sim.Second.Body.xMax, Is.EqualTo(8).Within(0.001f));
        }

        [Test]
        public void KoClampsHealthAndStopsTheFight()
        {
            var sim = new CombatSimulation(definition, definition, 0.85f);
            for (int i = 0; i < 7; i++)
            {
                sim.Press(sim.First, Command.Throw);
                Advance(sim, 43);
            }
            Assert.That(sim.Winner, Is.SameAs(sim.First));
            Assert.That(sim.Second.Health, Is.Zero);
            Assert.That(sim.Second.State, Is.EqualTo(FighterState.KO));
            int tick = sim.Tick;
            Advance(sim, 10);
            Assert.That(sim.Tick, Is.EqualTo(tick));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RapidWhiffsKeepTimeAndReleaseMovement(bool mixed)
        {
            var sim = new CombatSimulation(definition, definition);
            for (int tick = 0; tick < 600; tick++)
            {
                sim.Press(sim.First, mixed ? CycleAttack(tick) : Command.Light);
                sim.Press(sim.Second, mixed ? CycleAttack(tick + 2) : Command.Light);
                sim.Step();
                Assert.That(sim.Tick, Is.EqualTo(tick + 1));
            }

            Assert.That(sim.First.Health, Is.EqualTo(800));
            Assert.That(sim.Second.Health, Is.EqualTo(800));
            Assert.That(sim.Finished, Is.False);
            AssertMovementResumes(sim);
        }

        [Test]
        public void MixedCloseRangeSpamRecoversFromCombatStun()
        {
            var sim = new CombatSimulation(definition, definition, 0.85f);
            bool sawBlockstun = false;
            bool sawHitstun = false;
            for (int tick = 0; tick < 120; tick++)
            {
                bool guarding = tick < 48;
                sim.Hold(sim.Second, 0, false, guarding);
                sim.Press(sim.First, CycleAttack(tick));
                if (!guarding) sim.Press(sim.Second, CycleAttack(tick + 2));
                sim.Step();
                sawBlockstun |= sim.Second.State == FighterState.Blockstun;
                sawHitstun |= sim.First.State == FighterState.Hitstun || sim.Second.State == FighterState.Hitstun;
                Assert.That(sim.Tick, Is.EqualTo(tick + 1));
            }

            Assert.That(sawBlockstun, Is.True);
            Assert.That(sawHitstun, Is.True);
            Assert.That(sim.First.Health, Is.Positive);
            Assert.That(sim.Second.Health, Is.Positive);
            Assert.That(sim.Finished, Is.False);
            AssertMovementResumes(sim);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void CloseRangeSpamOnlyStopsTimeAtKo(bool mixed)
        {
            var sim = new CombatSimulation(definition, definition, 0.85f);
            for (int tick = 0; tick < 600 && !sim.Finished; tick++)
            {
                sim.Press(sim.First, mixed ? CycleAttack(tick) : Command.Light);
                sim.Step();
                Assert.That(sim.Tick, Is.EqualTo(tick + 1));
            }

            Assert.That(sim.Finished, Is.True);
            Assert.That(sim.Winner, Is.SameAs(sim.First));
            Assert.That(sim.Second.Health, Is.Zero);
            Assert.That(sim.Second.State, Is.EqualTo(FighterState.KO));
            int finalTick = sim.Tick;
            for (int tick = 0; tick < 60; tick++)
            {
                sim.Press(sim.First, CycleAttack(tick));
                sim.Press(sim.Second, CycleAttack(tick + 2));
                sim.Step();
            }

            Assert.That(sim.Tick, Is.EqualTo(finalTick));
        }

        private static Command CycleAttack(int tick) => (Command)((int)Command.Light + tick % 4);

        private static void AssertMovementResumes(CombatSimulation sim)
        {
            float firstStart = sim.First.Position.x;
            float secondStart = sim.Second.Position.x;
            int startTick = sim.Tick;
            sim.Hold(sim.First, -1, false, false);
            sim.Hold(sim.Second, 1, false, false);
            Advance(sim, 75);
            Assert.That(sim.Tick, Is.EqualTo(startTick + 75));
            Assert.That(sim.First.State, Is.EqualTo(FighterState.Walk));
            Assert.That(sim.Second.State, Is.EqualTo(FighterState.Walk));
            Assert.That(sim.First.Position.x, Is.LessThan(firstStart));
            Assert.That(sim.Second.Position.x, Is.GreaterThan(secondStart));
        }
    }
}
