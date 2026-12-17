# Technical standards

TS-01 — Unity 2022.3.62f3 LTS, Built-in Render Pipeline and C# remain the baseline. No engine or pipeline migration.

TS-02 — MonoBehaviour for scene lifecycle, Unity adapters and component integration; plain C# for independently testable rules and state. Avoid unnecessary inheritance and per-component Update loops.

TS-03 — ScriptableObject for authored definitions with stable IDs; runtime copies/state and versioned save DTOs remain separate. Validate references and duplicate IDs.

TS-04 — Explicit finite state machines for fighter actions and battle lifecycle; keep application mode, pause and fighter state distinct. Avoid a general-purpose state-machine framework initially.

TS-05 — Use scoped C# events for notifications, direct calls for commands and queries; unsubscribe on lifecycle exit. Avoid a global event bus and implicit event ordering.

TS-06 — Retain existing legacy Input Manager initially, behind player command adapter. Capture input edges in Update, buffer for simulation consumption; AI uses the same command contract. Evaluate Input System package only if justified by remapping/device requirements.

TS-07 — Proposed authoritative 60 Hz combat tick using FixedUpdate and fixedDeltaTime = 1/60 after a controlled test. Use one session coordinator for explicit tick ordering; no independent competing gameplay clocks. Test render-rate variation, pause, input edges, hit detection and catch-up. Do not change ProjectSettings yet.

TS-08 — Unity Physics 2D with Rigidbody2D and Collider2D for movement and boundaries; explicit hitbox/hurtbox queries or controlled trigger processing for combat. Define physics/query ordering and duplicate-hit prevention in prototype; do not promise deterministic cross-machine simulation. Assign sprites before colliders, set explicit dimensions and validate shapes.

TS-09 — Animator for visual state and transitions; simulation owns startup/active/recovery and damage. Animation events may drive presentation, not authoritative hit timing. Validate synchronization.

TS-10 — uGUI Canvas, TextMeshPro where available/justified, CanvasScaler reference 1920×1080 and 16:9 target. AudioSource/AudioMixer for music, SFX and volume; built-in Camera and 2D effects initially. Confirm package availability before installing.

TS-11 — Local versioned JSON save DTOs under Application.persistentDataPath; validate schema and IDs, use temporary file and safe replacement/backup with recovery tests. PlayerPrefs only for noncritical preferences if useful; never authoritative campaign save.

TS-12 — Unity SceneManager asynchronous loading where useful; prefabs for reusable fighters and arena components. Explicit composition root and session disposal; avoid persistent singleton proliferation. Scene mapping deferred to 9.9.

TS-13 — Unity Test Framework Edit Mode/Play Mode where available, pure C# rule tests, manual gameplay checks and Profiler. Verify installed packages before adding dependencies. MCP readiness and manual Play Mode workflow remain in force.

TS-14 — Patterns: composition, finite state machine, strategy for encounter rules, observer for scoped notifications, adapter for input/Unity integration, simple factory for session/fighter creation where justified. No ECS, external DI, global service locator or generic framework by default.

## Approved implementation conventions

A01–A17 approved: Unity 2022.3.62f3, Built-in, C#, MonoBehaviour/plain C#, ScriptableObject, FSM, direct calls/scoped events, legacy input initially, 60 Hz, Physics 2D, Animator, uGUI/TMP, AudioSource/Mixer, versioned JSON, Unity Test Framework/manual tests, lightweight patterns, justified dependencies. TS-01–14 retain validation gates.

B01–B07 approved: Assets/_Game and separate ThirdParty; create folders only as needed. _Game/Art/{Characters,Environments,UI,VFX,Narrative}; Audio/{Music,SFX,Ambient,Mixers}; Animations; Data/{Fighters,Moves,Abilities,Encounters,Stages,Narrative,Progression}; Prefabs/{Characters,Combat,Environments,UI,Systems}; Scenes/{Core,Menus,Combat,Narrative,Training}; Scripts/{Core,Campaign,Combat,Characters,Narrative,Progression,Persistence,Presentation,Training,Editor}; Settings; Tests/{EditMode,PlayMode}. Preserve Packages, ProjectSettings, docs and root repository files.

C01–C07 approved: PascalCase scripts/scenes/namespaces; PF_, SPR_, ANIM_, AC_, SO_, MAT_, TEX_, SFX_, BGM_, VFX_, PF_UI_ prefixes; stable snake_case data IDs; kebab-case documentation and type/kebab-case branches. English technical names, original Indonesian gameplay terminology, meaningful names, preserve .meta files, record asset sources/licenses.

D01–D15 approved: PascalCase types/methods/properties, camelCase fields/locals, private fields by default, SerializeField for Inspector, Penebusan.* namespaces, single responsibility, composition, limited singletons, no magic numbers or unnecessary Update loops, validate references, unsubscribe events, no empty catches, explain reasoning in comments, no unexplained new compiler warnings.

E01–E12 approved: Bootstrap, MainMenu, reusable Narrative and Combat, dedicated Training; shared fighter prefab and variants, configurable arenas, explicit lifecycle, no missing references/scripts, validate collider dimensions/shapes, isolated test scenes, limited DontDestroyOnLoad. Special scenes only when justified.

Create module subfolders on first use. Keep the five scene roles independent of story content. Use the local scene path as the bootstrap destination and validate against the enabled build list. The first physics acceptance test uses an isolated 2D world and fixed-duration steps before retaining a global timing change.
