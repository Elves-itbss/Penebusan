# Unity MCP functional test report

**Project:** Penebusan  
**Test date:** 2026-12-17  
**Verdict:** GO FOR DEVELOPMENT — WITH DOCUMENTED TOOLING LIMITATIONS

## Objective and scope

Qualify Unity MCP for development of the Windows 2D project before creating production gameplay. The exercise covered Editor connectivity, isolated asset and scene creation, script compilation and attachment, save verification, physics configuration, Play Mode observation, manual gameplay and recovery. Production builds, performance profiling and long-duration transport reliability were outside the acceptance scope.

Unity 2022.3.62f3 LTS used the Built-in Render Pipeline and MCP for Unity 10.3.0 at revision `81542a7e86` over HTTP Local. The starting branch was `test/unity-mcp`; the working tree was clean. Four historical `SUCCEEDED(hr)` assertions were recorded at the original functional-test preflight. Later Console snapshots have separate baselines. [Environment baseline](environment-setup.md)

## Temporary fixture and movement implementation

The isolated scene was `Assets/_MCPTest/Scenes/MCP_FunctionalTest.unity`. It used one local 1 × 1 pixel PNG imported as a single sprite at 1 pixel per unit, centered pivot, Tight mesh with four vertices, point filtering and no compression. Its measured local XY bounds were −0.5 to +0.5 on both axes.

| Root object | Initial components and configuration |
|---|---|
| Main Camera | Transform at (0, 0, −10), Camera tagged MainCamera, orthographic size 5, AudioListener |
| Player | Origin, unit scale, cyan SpriteRenderer, BoxCollider2D, simulated dynamic Rigidbody2D, movement component |
| Ground | Position (0, −3, 0), scale (10, 1, 1), gray SpriteRenderer and BoxCollider2D; static obstacle with no Rigidbody2D |
| TestObstacle | Position (2, 0, 0), unit scale, orange SpriteRenderer and BoxCollider2D; static obstacle with no Rigidbody2D |

`Assets/_MCPTest/Scripts/MCPTestPlayerMovement.cs` requires a Rigidbody2D and caches it in Awake. Update reads the existing legacy Horizontal and Vertical axes for WASD and arrow keys and clamps the input vector to unit magnitude. FixedUpdate applies velocity from the input vector and the serialized movement speed, default 5. The Player body had mass 1, gravity scale 0 and Z rotation frozen. Unity resolved the compiled type and the scene hierarchy confirmed attachment.

## Collider defect, correction and validation

The first setup added the renderer and box before assigning the sprite, leaving box size implicit. Component presence passed the initial inspection. Manual Inspector review exposed a shape-verification warning. Read-only inspection then found all three boxes enabled, non-trigger, at zero offset, with local size (0.0001, 0.0001), zero shapes and error state NoShapes. Their live bounds collapsed to a point. The saved scene contained those same sizes. Initialization before sprite assignment is a plausible explanation; the exact engine initialization path was unverified.

Through MCP in Edit Mode, the three existing boxes were resized to the measured sprite-local size (1, 1). Existing zero offsets were preserved. Component identities and other component configurations were checked before saving.

| Object | Corrected world XY min → max | Final physics result |
|---|---|---|
| Player | (−0.5, −0.5) → (0.5, 0.5) | 1 shape, None |
| Ground | (−5, −3.5) → (5, −2.5) | 1 shape, None |
| TestObstacle | (1.5, −0.5) → (2.5, 0.5) | 1 shape, None |

Each box matched its renderer. The Ground Transform supplied the tenfold width. The complete pre/post scene text differed only in the three box size values.

## Controlled transport and runtime observations

Times below are Bangkok local time on the test date. The initial Edit Mode control contained an unexpected Play Mode reload and was excluded. Focus was sampled at checkpoints; continuous focus control was unverified.

| Observation | Tool-verified result |
|---|---|
| Repeated Edit Mode idle control, 14:22:40–14:24:10 | No WebSocket disconnect in 90 seconds |
| Play Mode idle, 14:26:52–14:28:22 | Fresh playing-and-ready state at the boundaries; no disconnect in 90 seconds. The preceding transition took 28.531 seconds from plug-in registration to tool registration. |
| Play Mode with one read, starting 14:28:24 | Player query succeeded at +30.002 seconds. The nominal endpoint was 14:29:54; the actual endpoint inspection was delayed to 14:35:54. The same session remained connected. |
| Runtime Player read | Origin, zero rotation, unit scale, dynamic body, zero velocity at the instant sampled, gravity scale 0, rotation frozen. This snapshot verified runtime configuration. |
| Historical and recovery evidence | Earlier sessions lasted 39.997 and 40.012 seconds. The controlled windows did not reproduce those losses. After a later Windows sleep/resume, a stale-pong closure and a separate 39.442-second session loss occurred. A stop command lost its response; manual intervention and fresh state checks were required. |

## Manual gameplay acceptance

**User-confirmed runtime results:** All twelve checks passed after collider correction.

| Area | Checks passed by the user |
|---|---|
| Input and movement | WASD, arrow keys, diagonal movement, movement stopping |
| Physics | Gravity behavior, Ground collision, TestObstacle collision, collision resistance, movement recovery, rotation constraints |
| Presentation and usability | Sprite rendering, Editor responsiveness |

Acceptance of these behaviors rests on manual play. The earlier automated runtime read observed a stationary Player and did not exercise directional input or physical contact.

## Post-test verification and dependency audit

- Unity returned to Edit Mode with no compilation or domain reload pending. The Player returned to the origin, the movement component retained speed 5, and all three boxes retained one valid shape. The saved scene matched the corrected snapshot and had no unsaved edits.
- The post-test Console snapshot was empty. The server recorded one code 1005 disconnect at 17:37:11.566, re-registration 5.031 seconds later, and tool registration another 0.117 seconds later. A Play Mode reload occurred in the same interval; the closing mechanism was unverified. At the later pre-cleanup audit, one assertion with the known HRESULT signature was again visible.
- Unity's recursive dependency query returned only SampleScene for the original scene. The temporary scene depended on its own movement script and sprite. A scan of seven temporary GUIDs plus paths and names found no external references in other project assets, packages, settings or tracked files. Build Settings contained only the enabled original SampleScene.
- At pre-cleanup audit, SampleScene, both package manifests and all tracked files matched HEAD. Local main, locally recorded origin/main and the test branch pointed to `160039a`. Ten untracked fixture files (including metadata) and the separate untracked scene-template settings file remained. These counts predate the permanent documentation.

## Authorized cleanup and final verification

Unity opened the original SampleScene in Single mode before removing the audited fixture through AssetDatabase. Cleanup removed 10 files (the scene, script, sprite and seven metadata files) and four directories. All eight protected SHA-256 hashes matched across deletion: SampleScene and its metadata, the three development documents as they existed at cleanup, SceneTemplateSettings.json and both package manifests. Compilation and domain reload completed successfully. MCP automatically reconnected and registered all 36 tools.

Final inspection found one clean, loaded scene in Edit Mode. SampleScene remained the sole enabled build scene. Its only object, Main Camera, retained Transform, Camera and AudioListener. No missing scripts or broken serialized references were identified. The scene, its metadata, the 22 tracked project settings and both package manifests matched HEAD. The Console contained no warnings or errors. Preserve the verified scene-template settings for a recommended separate Step 8.14 commit.

**AssetDatabase qualification.** The seven deleted GUIDs still returned their former paths in this Editor session. Physical inspection found no fixture files or directories. Existing-only GUID queries returned empty, asset loads returned null, and all folder-validity checks returned false. No temporary references appeared in Assets, Packages or ProjectSettings.

## Acceptance decision

The isolated fixture compiled, persisted and retained validated shapes; the user confirmed all gameplay checks; the original project and build scene list remained intact; the MCP connection recovered and served fresh reads. These criteria support **GO FOR DEVELOPMENT — WITH DOCUMENTED TOOLING LIMITATIONS**. Automated Play Mode transitions and uninterrupted MCP availability remain outside the pass claim. Authorized cleanup is complete. [Issue register](known-issues.md)
