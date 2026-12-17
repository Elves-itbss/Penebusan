# System architecture

## Architecture principles

AP-01 — Lightweight modularity: organize by responsibility; no mandatory manager per requirement.

AP-02 — Composition first: reusable fighter components, separate player/AI input sources, boss-specific extensions.

AP-03 — Separate configuration, runtime state and persistence; never mutate shared static definitions to store session state.

AP-04 — Combat simulation at 60 Hz independent of rendering; animation presents authoritative combat state; verify timing and pause behavior.

AP-05 — Encounter-specific rules and event-driven progression; scripted defeat is distinct from ordinary defeat.

AP-06 — Explicit ownership and dependencies; avoid circular dependencies, global mutable state and unnecessary singletons.

AP-07 — Presentation separated from gameplay decisions; UI, audio and VFX consume state and events.

AP-08 — Testability and evidence: isolate pure logic where useful; verify gameplay manually and automate appropriate checks.

AP-09 — Retain Unity 2022.3.62f3 and Built-in pipeline; justify dependencies and avoid premature frameworks.

AP-10 — Performance and portability: profile on agreed hardware, avoid per-tick allocations where practical, use portable asset references.

AP-11 — AI and version control discipline: scoped edits, stable IDs, explicit approval, inspect Git and actual Editor state before retrying MCP writes.

AP-12 — NPC-only necklace mechanic: no player input, ability, resource or progression dependency.

## Constraints

- AC-01 — Retain Unity LTS.
- AC-02 — Retain the Built-in Render Pipeline.
- AC-03 — Keep module boundaries lightweight.
- AC-04 — Prioritize single-player.
- AC-05 — Defer local Versus.
- AC-06 — Exclude EXP leveling.
- AC-07 — Justify new dependencies.
- AC-08 — Develop the vertical slice first.
- AC-09 — Validate the 60 Hz combat clock.
- AC-10 — Use data-driven configuration.
- AC-11 — Restrict Godaan Kalung to the NPC that seizes the necklace.
- AC-12 — Obtain separate implementation approval.

## Responsibilities and dependencies

SA-01 — Composition root and Game Core: initialize services, select game mode, coordinate scene loading and session lifecycle. No gameplay logic in the bootstrap.

SA-02 — Campaign: own stage and encounter sequence; request narrative and battle sessions; consume outcomes and coordinate progression and checkpoint requests.

SA-03 — Combat: own battle, round, timer, simulation clock, fighter state, actions, hit resolution, resources and outcome evaluation. Receive encounter configuration and input commands; return typed outcomes.

SA-04 — Characters: shared fighter components with player or AI command sources; compose enemy-specific effects and phase behavior. Godaan Kalung applies only to the NPC that seizes the necklace.

SA-05 — Narrative: own dialogue sequence and narrative events; report completion to Campaign; do not directly mutate combat or saved progress.

SA-06 — Progression: own power level, stats, ability availability and transformation progression; consume authorized campaign/battle events; expose snapshots to combat initialization and UI.

SA-07 — Game Data: immutable fighter, move, encounter, stage and narrative definitions with stable IDs; runtime instances remain separate.

SA-08 — Persistence: serialize versioned progress snapshots and settings; load and validate before restoring campaign state; checkpoint only at authorized boundaries.

SA-09 — Presentation: HUD, animation, audio, camera and effects observe read-only state and events; UI commands enter through input or session controllers.

SA-10 — Training: configure an independent combat session with unlocked moves and unlimited HP; read campaign unlocks without writing campaign progress. Future local Versus reuses input and combat boundaries.

SA-11 — Dependency direction: composition root wires modules; Campaign coordinates Narrative, Combat, Progression and Persistence through narrow contracts; Combat depends on definitions and commands, never Campaign, UI or save storage. Presentation observes public contracts. Avoid circular references; contracts need not imply separate assemblies.

SA-12 — Lifecycle: bootstrap → menu → load/new campaign → narrative → encounter setup → 60 Hz battle → typed outcome → progression/narrative → authorized checkpoint → next encounter/stage or epilogue → menu. Ordinary defeat retries encounter; scripted defeat advances narrative; special outcomes follow encounter policy. Pause suspends gameplay timing; detailed scheduling deferred to 9.4.

## Foundation lifecycle

Bootstrap starts MainMenu through Unity scene loading in Single mode. The bootstrap object ends with its scene. MainMenu, Narrative, Combat and Training are standalone presentation shells; no campaign state, persistent singleton or gameplay navigation is needed for this gate.
