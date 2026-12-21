using UnityEngine;

namespace Penebusan.Combat
{
    public sealed class GrayboxCombat : MonoBehaviour
    {
        [SerializeField] private GrayboxFighter first;
        [SerializeField] private GrayboxFighter second;
        [SerializeField] private Camera arenaCamera;
        [SerializeField] private EncounterDefinition[] encounters;
        [SerializeField] private CombatHud hud;
        [SerializeField] private bool configuredByScene;

        private static readonly KeyCode[] FirstActions =
            { KeyCode.W, KeyCode.J, KeyCode.K, KeyCode.L, KeyCode.I };
        private static readonly KeyCode[] SecondActions =
            { KeyCode.UpArrow, KeyCode.Keypad1, KeyCode.Keypad2, KeyCode.Keypad3, KeyCode.Keypad0 };

        private CombatSimulation simulation;
        private double accumulator;
        private bool paused;
        private int encounterIndex;
        private EncounterMatch match;
        private StageOneProgression progression = new StageOneProgression();
        private bool training;
        public EncounterMatch Match => match;

        private bool HasEncounters => encounters != null && encounters.Length > 0;
        private EncounterDefinition Encounter => encounters[encounterIndex];

        public bool IsConfigured
        {
            get
            {
                if (!first || !arenaCamera || !first.IsConfigured) return false;
                if (!HasEncounters) return second && first != second && second.IsConfigured;
                if (!hud) return false;
                foreach (var encounter in encounters)
                    if (!encounter || !encounter.IsConfigured || encounter.Rafael != first.Definition) return false;
                return true;
            }
        }

        private void Awake()
        {
            if (!IsConfigured)
            {
                Debug.LogError("Graybox Combat requires configured fighters, encounter references when used, and an arena camera.", this);
                enabled = false;
                return;
            }

            if (configuredByScene) return;
            if (HasEncounters) hud.Bind(TogglePause, Retry, NextRound, StartPractice,
                () => SelectEncounter(0), () => SelectEncounter(1));
            ResetFight();
        }

        private void ResetFight(bool practice = false)
        {
            if (HasEncounters)
            {
                if (second)
                {
                    second.gameObject.SetActive(false);
                    Destroy(second.gameObject);
                }
                second = Instantiate(Encounter.OpponentPrefab, transform);
                second.name = Encounter.OpponentName;
                match = new EncounterMatch(Encounter, progression, practice, training);
                simulation = match.Simulation;
            }
            else simulation = new CombatSimulation(first.Definition, second.Definition);
            accumulator = 0;
            paused = false;
            DrawFight();
        }

        private void Update()
        {
            if (simulation == null) return;
            if (!configuredByScene && HasEncounters && Input.GetKeyDown(KeyCode.Alpha1)) { SelectEncounter(0); return; }
            if (!configuredByScene && HasEncounters && encounters.Length >= 2 && Input.GetKeyDown(KeyCode.Alpha2))
            {
                SelectEncounter(1);
                return;
            }
            if (Input.GetKeyDown(KeyCode.R))
            {
                Retry();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
                return;
            }
            if (HasEncounters && Input.GetKeyDown(KeyCode.Return)) { NextRound(); return; }
            if (!configuredByScene && HasEncounters && Input.GetKeyDown(KeyCode.P)) { StartPractice(); return; }
            if (!IsRunning) return;

            ReadInput(simulation.First, KeyCode.A, KeyCode.D, KeyCode.S, KeyCode.U, FirstActions);
            if (match == null)
                ReadInput(simulation.Second, KeyCode.LeftArrow, KeyCode.RightArrow,
                    KeyCode.DownArrow, KeyCode.RightShift, SecondActions);

            const double step = 1.0 / CombatSimulation.TickRate;
            // Bound catch-up after an Editor stall. Each simulated step still uses 1/60 s.
            accumulator += Mathf.Min(Time.unscaledDeltaTime, 0.25f);
            while (accumulator >= step && IsRunning)
            {
                if (match == null) simulation.Step();
                else match.Step();
                accumulator -= step;
            }
            DrawFight();
        }

        public bool BeginSceneMatch(string encounterId, int tier, bool isTraining, System.Action back,
            System.Action advance)
        {
            if (!configuredByScene || !IsConfigured || simulation != null) return false;
            encounterIndex = System.Array.FindIndex(encounters, item => item.EncounterId == encounterId);
            if (encounterIndex < 0) return false;
            progression = new StageOneProgression(tier);
            training = isTraining;
            hud.Bind(TogglePause, Retry, NextRound, StartPractice, () => SelectEncounter(0), () => SelectEncounter(1));
            hud.SetSessionActions(back, advance);
            ResetFight();
            return true;
        }

        public void ShowSessionMessage(string message) => hud.ShowSessionMessage(message);

        private void SelectEncounter(int index)
        {
            if (index >= encounters.Length) return;
            encounterIndex = index;
            ResetFight();
        }

        private bool IsRunning => match == null ? !paused && !simulation.Finished : match.IsRunning;

        private void TogglePause()
        {
            if (match == null) paused = !paused;
            else match.TogglePause();
            DrawFight();
        }

        private void Retry()
        {
            if (match == null) { ResetFight(); return; }
            if (configuredByScene && match.Finished && match.RafaelWonRound) return;
            match.Retry();
            RefreshRound();
        }

        private void NextRound()
        {
            if (match == null || match.Finished || match.Result == RoundEnd.None) return;
            match.NextRound();
            RefreshRound();
        }

        private void RefreshRound()
        {
            simulation = match.Simulation;
            accumulator = 0;
            DrawFight();
        }

        private void StartPractice()
        {
            if (!progression.CanPractice) return;
            int index = System.Array.FindIndex(encounters, item => item.UnlocksTangkisanSuci);
            if (index < 0) return;
            encounterIndex = index;
            ResetFight(true);
        }

        private void ReadInput(CombatSimulation.Fighter fighter, KeyCode left, KeyCode right,
            KeyCode crouch, KeyCode guard, KeyCode[] actions)
        {
            simulation.Hold(fighter, (Input.GetKey(right) ? 1 : 0) - (Input.GetKey(left) ? 1 : 0),
                Input.GetKey(crouch), Input.GetKey(guard));
            if (Input.GetKeyDown(guard)) simulation.PressGuard(fighter);
            for (int i = 0; i < actions.Length; i++)
                if (Input.GetKeyDown(actions[i])) simulation.Press(fighter, (Command)i);
        }

        private void DrawFight()
        {
            bool roundEnded = match != null && match.Result != RoundEnd.None;
            bool firstWon = roundEnded ? match.RafaelWonRound : simulation.Winner == simulation.First;
            bool secondWon = roundEnded ? !match.RafaelWonRound : simulation.Winner == simulation.Second;
            bool presentationPaused = match != null ? match.Paused : paused;
            first.Show(simulation, simulation.First, firstWon, presentationPaused);
            second.Show(simulation, simulation.Second, secondWon, presentationPaused);
            float top = Mathf.Max(4f, Mathf.Max(simulation.First.Body.yMax, simulation.Second.Body.yMax) + 0.5f);
            arenaCamera.transform.position = new Vector3(0f, (top - 1f) / 2f, -10f);
            arenaCamera.orthographicSize = Mathf.Max((top + 1f) / 2f,
                (CombatSimulation.HalfArena + 0.5f) / Mathf.Max(0.1f, arenaCamera.aspect));
            if (match != null) hud.Show(match, progression);
        }

        private void OnGUI()
        {
            if (simulation == null || HasEncounters) return;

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
