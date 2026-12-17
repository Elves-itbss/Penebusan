# Foundation validation

## Preflight

PASS — Clean local main, origin/main and live main matched 5524bf9a27dcc0ba71c360c26f35836f510c11f0. Branch feature/architecture-foundation created from that commit. Original scene and build entry: Assets/Scenes/SampleScene.unity. Unity 2022.3.62f3, Built-in, legacy input, 36 MCP project tools, Edit Mode idle. Baseline Console: four SUCCEEDED(hr) assertions and one WebSocket connection-closed warning. No compiler error reported.

## Implementation and configuration

| Setting | Preflight | Retained foundation |
|---|---|---|
| Enabled scenes, in build order | SampleScene | Bootstrap, MainMenu, Narrative, Combat, Training. Original SampleScene preserved on disk and restored as the clean active Editor scene. |
| Fixed Timestep | 0.02 s (50 Hz) | 0.016666668 s serialized, approximately 1/60 s at runtime. Selected for AD-21 and TS-07 after the isolated solver check. Maximum allowed timestep remains 0.33333334 s. |
| Input | Legacy Input Manager, Horizontal and Vertical keyboard axes | Unchanged. No new player bindings. |
| Physics | FixedUpdate; gravity (0, −9.81); velocity/position iterations 8/3 | Unchanged. Default physics layers and sorting layer; no custom tags needed for startup or shell scenes. |
| Packages and graphics | Unity Test Framework 1.1.33, uGUI 1.0.0, TMP 3.0.7, MCP 10.3.0, Built-in pipeline | Unchanged. |

The only production script is ApplicationBootstrap in Penebusan.Core. Its serialized destination points to the enabled MainMenu path. Bootstrap loads that destination asynchronously in Single mode and is unloaded with its scene. Four shells each contain one orthographic Main Camera with an AudioListener. No gameplay state, persistent object, input adapter, UI flow, campaign implementation or new external package is needed for this startup path.

## Results on 2026-12-17

| Status | Check | Evidence and limits |
|---|---|---|
| PASS | Approved architecture | Preserved 85 functional and 14 non-functional requirements, AD-01–30, AP-01–12, AC-01–12, SA-01–12, TS-01–14 and all 99 grouped approvals. DQ-02 takes precedence. No architecture deviation identified. |
| PASS | Compilation and script loading | Unity resolved Penebusan.Core.ApplicationBootstrap. Final scriptCompilationFailed was false. No new compiler warning identified. |
| PASS | Edit Mode | Four of four passed. One build-order check and three isolated solver tests. The first harness failed at setup because CreateScene with local physics requires Play Mode. The corrected harness uses an Editor preview scene, verifies its physics world differs from the default, and closes it after each case. |
| PASS | Timing and physics | Before changing the global setting, a dynamic box fell onto a static floor over 120 simulated ticks at 1/60 s. At each of 30, 60 and 120 synthetic frame groupings per second, the boxes had one valid shape each, contact was present, and final body height was within 0.04 units of the expected resting height. |
| PASS | Play Mode | One of one passed via Unity Test Framework. The test loaded Bootstrap, observed MainMenu within its deadline, checked the configured fixed timestep and read both legacy axes. All three other shells loaded in Single mode with orthographic cameras. No unexpected runtime exception in the test result. |
| PASS | Persistence and references | Reopened all five saved scenes additively for inspection and closed each. Zero missing scripts or broken serialized object references, correct roots, and the bootstrap script dependency was present. The runtime test also resolved its string scene destination. |
| PASS | MCP and Git scope | MCP served fresh state, asset and scene reads and test results. New assets and folders have Unity metadata. Two tracked configuration changes are retained: EditorBuildSettings.asset and TimeManager.asset. SampleScene, original metadata, input, Physics 2D settings, package files and Phase 8 docs match the baseline. No staged files or commits. |
| WARNING | Editor transport and runner settings | MCP reconnected across compilation. A known WebSocket initialization warning appeared during import; the post-test Console query returned zero warning/error entries. The runner temporarily changed Enter Play Mode options and runInBackground. Restored both live values and verified the two serialized settings files against HEAD. Existing native assertions remain unresolved. |
| NOT TESTED | Render performance and gameplay input | Synthetic groupings exercise scheduler arithmetic and 2D contact. Actual device FPS, keyboard edge latency, chords, and cross-machine simulation equivalence were not measured. No combat input pipeline or pause system is implemented in this foundation. |
| NOT TESTED | Player build and manual review | No standalone Windows build or fresh manual gameplay run. Phase 8 acceptance applies to the former fixture. No manual interaction was needed to complete the Phase 9.5 automated lifecycle test. |

## Acceptance gate

The project owner accepted Phase 9.5 with the documented limitations and authorized the Phase 9.6 baseline publication. The acceptance evidence is the four Edit Mode cases and one Play Mode case recorded above. No additional gameplay or standalone build validation was performed during finalization.
