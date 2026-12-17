# Architecture decision register

AD-01 through AD-30 were approved on 2026-12-17. Historical open questions clarify boundaries; DQ-02 is superseded by the binding NPC-only correction in the requirements register.

### AD-01 — Architecture complexity

Status: APPROVED | Recommendation: Lightweight Modular.

Alternatives: Simple monolithic; enterprise architecture. Context and rationale: Balance delivery speed and maintainability. Expected consequences: Clear responsibilities; abstraction only when justified.

Related requirements: NFR-03, NFR-04, NFR-07. Open question: How much separation is useful?

### AD-02 — Primary input

Status: APPROVED | Recommendation: Keyboard.

Alternatives: Gamepad-first; both at launch. Context and rationale: Accessible PC development and testing. Expected consequences: Define bindings and input routing.

Related requirements: CORE-05, NFR-06. Open question: Which controls and remapping?

### AD-03 — Gamepad support

Status: APPROVED | Recommendation: Future optional support.

Alternatives: Launch support; no support. Context and rationale: Limit initial scope. Expected consequences: Avoid unnecessary device-specific assumptions.

Related requirements: CORE-05. Open question: Required for release?

### AD-04 — Combat format

Status: APPROVED | Recommendation: Real-time 1v1.

Alternatives: Turn-based; multiple opponents. Context and rationale: Align with working fighting concept. Expected consequences: Battle lifecycle and two fighter roles.

Related requirements: CBT-01, CBT-12. Open question: Confirm combat format.

### AD-05 — Combat movement

Status: APPROVED | Recommendation: Horizontal movement, jump, crouch, auto-facing and dash after power level 2.

Alternatives: Horizontal only; additional movement. Context and rationale: Support candidate side-view combat. Expected consequences: Jump physics and aerial states if approved.

Related requirements: CBT-02, CBT-09, CBT-15. Open question: Is jumping required?

### AD-06 — Narrative structure

Status: APPROVED | Recommendation: Linear story.

Alternatives: Branching dialogue; multiple endings. Context and rationale: Control narrative scope. Expected consequences: Sequential dialogue data.

Related requirements: NAR-02, NAR-04, NAR-07. Open question: Are choices or branches required?

### AD-07 — Stage progression

Status: APPROVED | Recommendation: Prologue, sequential stages 1–5 with ordered encounters, and epilogue.

Alternatives: Stage selection; nonlinear progression. Context and rationale: Align with working story scope. Expected consequences: Track stage completion and next stage.

Related requirements: CORE-04, PRG-01, PRG-04. Open question: Can stages be replayed?

### AD-08 — Save system

Status: APPROVED | Recommendation: Local automatic boss checkpoints and Stage 5 encounter checkpoints.

Alternatives: Manual saves; stage-only saves; no save. Context and rationale: Preserve progress with limited complexity. Expected consequences: Define checkpoint and save schema.

Related requirements: CORE-07, PRG-03, NFR-09. Open question: When is progress saved?

### AD-09 — Defeat handling

Status: APPROVED | Recommendation: Retry current encounter on ordinary defeat; Stage 2 Zlorath scripted defeat advances story; Morwen and Mezoth use special retry rules.

Alternatives: Restart stage; return to menu. Context and rationale: Reduce repeated narrative on defeat. Expected consequences: Reset battle state consistently.

Related requirements: CBT-12, UI-09. Open question: What is retained after defeat?

### AD-10 — Ability progression

Status: APPROVED | Recommendation: Event-based power and stat recovery, conditional abilities, NPC-only Godaan Kalung triggered by necklace seizure, and encounter-only Mikael Holy Sword.

Alternatives: Temporary abilities; stage-specific loadouts. Context and rationale: Support narrative progression. Expected consequences: Track unlocked abilities.

Related requirements: CBT-10, PRG-02. Open question: Do all abilities remain available?

### AD-11 — Enemy architecture

Status: APPROVED | Recommendation: Shared fighter foundation with unique AI and abilities.

Alternatives: Separate enemy implementations; fully shared behavior. Context and rationale: Reuse validated combat logic. Expected consequences: Define shared and opponent-specific behavior.

Related requirements: CBT-01, CBT-10, CBT-11. Open question: Which mechanics differ by opponent?

### AD-12 — Dialogue presentation

Status: APPROVED | Recommendation: Character portraits, background and dialogue box.

Alternatives: Text only; cinematic scenes. Context and rationale: Support visual novel presentation. Expected consequences: Reusable dialogue UI and data.

Related requirements: NAR-03, NAR-05, UI-03. Open question: Portrait and text presentation requirements?

### AD-13 — Voice acting

Status: APPROVED | Recommendation: Not required for initial release.

Alternatives: Full or partial voice acting. Context and rationale: Limit production scope. Expected consequences: Dialogue remains usable without voice.

Related requirements: NAR-01, AUD-01. Open question: Optional later?

### AD-14 — Reference resolution

Status: APPROVED | Recommendation: 1920 × 1080.

Alternatives: 1280 × 720; other reference size. Context and rationale: Common desktop UI reference. Expected consequences: Define scaling separately from actual output.

Related requirements: UI-02, UI-03, NFR-02. Open question: Minimum supported resolution?

### AD-15 — Aspect ratio

Status: APPROVED | Recommendation: 16:9.

Alternatives: Multiple aspect ratios; fixed viewport. Context and rationale: Consistent framing. Expected consequences: Define behavior on other displays.

Related requirements: VIS-01, NFR-02. Open question: Letterbox or adaptive layout?

### AD-16 — Frame rate

Status: APPROVED | Recommendation: 60 FPS rendering target, distinct from proposed 60 Hz combat simulation.

Alternatives: 30 FPS; scalable target. Context and rationale: Responsive fighting gameplay. Expected consequences: Measure performance on agreed hardware.

Related requirements: NFR-01, NFR-06. Open question: Benchmark conditions and minimum hardware?

### AD-17 — Game engine version

Status: APPROVED | Recommendation: Retain current Unity LTS.

Alternatives: Upgrade after compatibility review. Context and rationale: Preserve verified baseline. Expected consequences: Current version is established; retention policy is proposed.

Related requirements: NFR-02, NFR-13. Open question: What would justify an upgrade?

### AD-18 — Render pipeline

Status: APPROVED | Recommendation: Retain Built-in Render Pipeline.

Alternatives: Migrate to URP after evaluation. Context and rationale: Preserve current verified environment. Expected consequences: Current pipeline is established; retention policy is proposed.

Related requirements: VIS-04, NFR-01. Open question: Are future lighting needs incompatible?

### AD-19 — External packages

Status: APPROVED | Recommendation: Install only when justified.

Alternatives: Built-in only; broader package adoption. Context and rationale: Reduce dependency risk. Expected consequences: Review compatibility and benefit before installation.

Related requirements: NFR-13, NFR-14. Open question: What approval criteria apply?

### AD-20 — Development approach

Status: APPROVED | Recommendation: Vertical Slice First.

Alternatives: Build all systems first; stage-by-stage without slice. Context and rationale: Validate a complete gameplay loop early. Expected consequences: Stage 1 becomes reusable reference.

Related requirements: CORE-01, CBT-12, NAR-09, NFR-07. Open question: What defines slice completion?

### AD-21 — Combat Simulation Timing

Status: APPROVED | Recommendation: 60 Hz simulation independent of render FPS. Alternative: Render-driven timing. Rationale and consequence: Consistent frame data. Related requirements: CBT-16, CBT-17. Open question: Tick scheduling and pause behavior. Owner approval: Approved, 17 December 2026.

### AD-22 — Combat Data Architecture

Status: APPROVED | Recommendation: Data-driven move and fighter definitions. Alternative: Hardcoded definitions. Rationale and consequence: Reusable tuning. Related requirements: CBT-03, CBT-17. Open question: Configuration schema. Owner approval: Approved, 17 December 2026.

### AD-23 — Encounter Architecture

Status: APPROVED | Recommendation: Ordered configurable encounters. Alternative: One scene per stage. Rationale and consequence: Support multi-fight stages. Related requirements: CORE-10. Open question: Scene mapping. Owner approval: Approved, 17 December 2026.

### AD-24 — Battle Rules

Status: APPROVED | Recommendation: Encounter-specific outcome and round policies. Alternative: Single universal rule. Rationale and consequence: Support scripted and special fights. Related requirements: CBT-22–25. Open question: Tutorial round rules. Owner approval: Approved, 17 December 2026.

### AD-25 — Status Effects

Status: APPROVED | Recommendation: Reusable configurable effects. Alternative: Boss-only scripts. Rationale and consequence: Support shared modifiers. Related requirements: CBT-21. Open question: Stack and duration semantics. Owner approval: Approved, 17 December 2026.

### AD-26 — Combat Resources

Status: APPROVED | Recommendation: Separate standard and encounter-specific resources. Alternative: Single universal meter. Rationale and consequence: Preserve distinct resource rules. Related requirements: CBT-20. Open question: Special costs. Owner approval: Approved, 17 December 2026.

### AD-27 — Boss Phases

Status: APPROVED | Recommendation: Condition/event-driven phases. Alternative: Hardcoded linear phases. Rationale and consequence: Support Morwen and Mezoth. Related requirements: CBT-25. Open question: Phase reset rules. Owner approval: Approved, 17 December 2026.

### AD-28 — Training Mode

Status: APPROVED | Recommendation: Reuse combat with training configuration. Alternative: Separate combat implementation. Rationale and consequence: Avoid duplicated logic. Related requirements: CORE-09, UI-14. Open question: Training unlock timing. Owner approval: Approved, 17 December 2026.

### AD-29 — Future Local Versus

Status: APPROVED | Recommendation: Defer implementation; separate input sources. Alternative: Implement at launch. Rationale and consequence: Preserve future scope. Related requirements: CORE-05, CORE-09. Open question: Future controller mapping. Owner approval: Approved, 17 December 2026.

### AD-30 — Narrative Integration

Status: APPROVED | Recommendation: Event-driven battle outcomes and progression. Alternative: Direct scene-specific scripts. Rationale and consequence: Support scripted defeat and unlocks. Related requirements: NAR-10, PRG-06–08. Open question: Checkpoint ordering. Owner approval: Approved, 17 December 2026.

## Consolidated approvals

The source records the 99 approvals as grouped ranges. Their original range IDs and grouping are retained below.

A01–A17 approved: Unity 2022.3.62f3, Built-in, C#, MonoBehaviour/plain C#, ScriptableObject, FSM, direct calls/scoped events, legacy input initially, 60 Hz, Physics 2D, Animator, uGUI/TMP, AudioSource/Mixer, versioned JSON, Unity Test Framework/manual tests, lightweight patterns, justified dependencies. TS-01–14 retain validation gates.

B01–B07 approved: Assets/_Game and separate ThirdParty; create folders only as needed. _Game/Art/{Characters,Environments,UI,VFX,Narrative}; Audio/{Music,SFX,Ambient,Mixers}; Animations; Data/{Fighters,Moves,Abilities,Encounters,Stages,Narrative,Progression}; Prefabs/{Characters,Combat,Environments,UI,Systems}; Scenes/{Core,Menus,Combat,Narrative,Training}; Scripts/{Core,Campaign,Combat,Characters,Narrative,Progression,Persistence,Presentation,Training,Editor}; Settings; Tests/{EditMode,PlayMode}. Preserve Packages, ProjectSettings, docs and root repository files.

C01–C07 approved: PascalCase scripts/scenes/namespaces; PF_, SPR_, ANIM_, AC_, SO_, MAT_, TEX_, SFX_, BGM_, VFX_, PF_UI_ prefixes; stable snake_case data IDs; kebab-case documentation and type/kebab-case branches. English technical names, original Indonesian gameplay terminology, meaningful names, preserve .meta files, record asset sources/licenses.

D01–D15 approved: PascalCase types/methods/properties, camelCase fields/locals, private fields by default, SerializeField for Inspector, Penebusan.* namespaces, single responsibility, composition, limited singletons, no magic numbers or unnecessary Update loops, validate references, unsubscribe events, no empty catches, explain reasoning in comments, no unexplained new compiler warnings.

E01–E12 approved: Bootstrap, MainMenu, reusable Narrative and Combat, dedicated Training; shared fighter prefab and variants, configurable arenas, explicit lifecycle, no missing references/scripts, validate collider dimensions/shapes, isolated test scenes, limited DontDestroyOnLoad. Special scenes only when justified.

F01–F10 approved: stable main, short-lived branches, Conventional Commits (feat/fix/refactor/docs/test/chore/perf), inspect status and diff, no force push or destructive operations without approval, test before merge, verify remote sync, evaluate LFS before large assets.

G01–G10 approved: owner controls design and gameplay acceptance; ChatGPT plans/reviews; Codex implements/verifies; MCP interacts with Editor. Read instructions, scope changes, no unapproved architecture changes or fabricated results, evidence and limitations required, human approval for destructive operations, update documentation.

H01–H13 approved: readiness, actual Editor state, postconditions, no blind retries, domain reload/reconnect, manual Play Mode preferred, avoid sleep, validate colliders, inspect console, isolate tests, monitor SUCCEEDED(hr), no speculative driver/engine changes, report incomplete operations.

I01–I08 approved: root AGENTS.md; English architecture docs; stable IDs; preserve Phase 8 docs; Google Docs review and approved Markdown reference; evidence required. Consolidated docs/architecture/{README.md,requirements.md,system-architecture.md,technical-standards.md,development-workflow.md,decision-register.md,validation-report.md}. AGENTS.md covers environment, architecture, folders, naming, coding, scenes/prefabs, MCP, Git, tests, approval and definition of done.
