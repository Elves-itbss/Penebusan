using UnityEngine;

namespace Penebusan.Combat
{
    public sealed class GrayboxCombat : MonoBehaviour
    {
        [SerializeField] private GrayboxFighter first;
        [SerializeField] private GrayboxFighter second;
        [SerializeField] private Camera arenaCamera;

        private static readonly KeyCode[] FirstActions =
            { KeyCode.W, KeyCode.J, KeyCode.K, KeyCode.L, KeyCode.I };
        private static readonly KeyCode[] SecondActions =
            { KeyCode.UpArrow, KeyCode.Keypad1, KeyCode.Keypad2, KeyCode.Keypad3, KeyCode.Keypad0 };

        private CombatSimulation simulation;
        private double accumulator;
        private bool paused;

        public bool IsConfigured => first && second && first != second && arenaCamera
            && first.IsConfigured && second.IsConfigured;

        private void Awake()
        {
            if (!IsConfigured)
            {
                Debug.LogError("Graybox Combat requires two configured fighter views and an arena camera.", this);
                enabled = false;
                return;
            }

            ResetFight();
        }

        private void ResetFight()
        {
            simulation = new CombatSimulation(first.Definition, second.Definition);
            accumulator = 0;
            paused = false;
            DrawFight();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetFight();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                paused = !paused;
                return;
            }
            if (paused || simulation.Finished) return;

            ReadInput(simulation.First, KeyCode.A, KeyCode.D, KeyCode.S, KeyCode.U, FirstActions);
            ReadInput(simulation.Second, KeyCode.LeftArrow, KeyCode.RightArrow,
                KeyCode.DownArrow, KeyCode.RightShift, SecondActions);

            const double step = 1.0 / CombatSimulation.TickRate;
            // Bound catch-up after an Editor stall. Each simulated step still uses 1/60 s.
            accumulator += Mathf.Min(Time.unscaledDeltaTime, 0.25f);
            while (accumulator >= step && !simulation.Finished)
            {
                simulation.Step();
                accumulator -= step;
            }
            DrawFight();
        }

        private void ReadInput(CombatSimulation.Fighter fighter, KeyCode left, KeyCode right,
            KeyCode crouch, KeyCode guard, KeyCode[] actions)
        {
            simulation.Hold(fighter, (Input.GetKey(right) ? 1 : 0) - (Input.GetKey(left) ? 1 : 0),
                Input.GetKey(crouch), Input.GetKey(guard));
            for (int i = 0; i < actions.Length; i++)
                if (Input.GetKeyDown(actions[i])) simulation.Press(fighter, (Command)i);
        }

        private void DrawFight()
        {
            first.Show(simulation, simulation.First);
            second.Show(simulation, simulation.Second);
            float top = Mathf.Max(4f, Mathf.Max(simulation.First.Body.yMax, simulation.Second.Body.yMax) + 0.5f);
            arenaCamera.transform.position = new Vector3(0f, (top - 1f) / 2f, -10f);
            arenaCamera.orthographicSize = Mathf.Max((top + 1f) / 2f,
                (CombatSimulation.HalfArena + 0.5f) / Mathf.Max(0.1f, arenaCamera.aspect));
        }

        private void OnGUI()
        {
            if (simulation == null) return;

            var a = simulation.First;
            var b = simulation.Second;
            string status = simulation.Finished ? (simulation.Winner == a ? "P1 wins" : "P2 wins")
                : paused ? "Paused" : "Tick " + simulation.Tick;
            GUI.Box(new Rect(8, 8, 345, 118), "");
            GUILayout.BeginArea(new Rect(16, 12, 330, 112));
            GUILayout.Label($"P1  HP {a.Health}  Energy {a.Energy}  {a.State}");
            GUILayout.Label($"P2  HP {b.Health}  Energy {b.Energy}  {b.State}");
            GUILayout.Label($"{status}   Esc pause   R reset");
            GUILayout.Label("P1  A/D W S   J/K/L I   U guard");
            GUILayout.Label("P2  Arrows   Numpad 1/2/3/0   Right Shift guard");
            GUILayout.EndArea();
        }
    }
}
