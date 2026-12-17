# Penebusan implementation guide

Penebusan is a single-player 2D fighting game with linear visual novel storytelling. Develop a Stage 1 vertical slice first. The owner controls game design and gameplay acceptance. Use the approved registers in [architecture](docs/architecture/README.md) and the operational history in [development](docs/development/known-issues.md).

## Environment and boundaries

Use Unity 2022.3.62f3 LTS, Built-in rendering, C#, legacy keyboard input, Physics 2D and the installed Unity Test Framework. Keep project-owned work under Assets/_Game. Separate future third-party assets. Preserve Unity metadata, SampleScene and the Phase 8 documents. Never add packages, change engine or rendering backend, or introduce ECS, network play or an external DI framework without separate approval.

## Architecture and ownership

Bootstrap owns startup and the initial scene transition. Campaign coordinates Narrative, Combat and Progression. Gameplay owns rules and timing; Presentation consumes state. Training configures an independent battle. Keep authored definitions, runtime state and save DTOs separate. Use MonoBehaviour for Unity integration and plain C# for independent logic. Compose components, use explicit references, direct commands and scoped events. Add a subsystem only when it has a concrete responsibility. Godaan Kalung affects only the NPC seizing the necklace; exclude it from every Rafael input, resource, cooldown and unlock.

## Project standards

Use the folder map and prefixes in [technical standards](docs/architecture/technical-standards.md). PascalCase types, methods, properties and scenes; camelCase fields and locals; private fields and SerializeField for Inspector references. Use Penebusan namespaces. Validate dependencies, unsubscribe handlers, avoid empty catches and per-frame work without a consumer. Use English technical names and preserve Indonesian game terms. Maintain stable data IDs. Put reusable objects in prefabs when actually reused. Keep a single active camera and listener where needed. Keep scene transitions explicit and validate references, collider shapes and bounds.

## Token-efficient development

Read only files relevant to the task. Reuse verified results and limit tool output to the evidence needed. Implement only the requested scope. Select tests and MCP operations that exercise the affected behavior. Keep reports concise and link to existing documentation instead of duplicating it.

## Workflow and completion

Read approved IDs, inspect Git and obtain fresh MCP readiness before writes. Work on a scoped feature branch; review the full diff, including .meta and settings. Record setting values before and after, validate in isolation first, and preserve existing user work. Prefer manual Play transitions when the bridge is unreliable. After a timeout read actual state before retrying. Do not clear diagnostics or change drivers to suppress assertions. Verify compilation, references, relevant Edit/Play tests, runtime behavior and scene postconditions. Report PASS, FAIL, WARNING, NOT TESTED or BLOCKED with evidence. Owner sign-off is required for gameplay acceptance, destructive actions, scope deviations and publication. No commits, merges or pushes in Phase 9.5. Definition of Done includes updated documentation, scoped diff, test evidence and explicit limitations.
