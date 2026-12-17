# Penebusan development environment

Verified on 2026-12-17. Penebusan is a Windows PC 2D game project. The team has accepted the development environment and the isolated movement and collision fixture ahead of production gameplay development. The fixture was removed after acceptance. Development resumes in `Assets/Scenes/SampleScene.unity`. See the [functional test report](unity-mcp-test-report.md).

## Verified baseline

| Component | Configuration or version | Evidence |
|---|---|---|
| Unity | 2022.3.62f3 LTS, Windows 64-bit standalone target | `ProjectSettings/ProjectVersion.txt` and live Editor project information |
| Rendering | Built-in Render Pipeline; Linear color space; Low quality selected during inspection | Live pipeline query and empty render-pipeline asset slots in Graphics and Quality Settings |
| OS and graphics | Windows 10 64-bit, build 19045; NVIDIA GeForce MX330; Direct3D 11, feature level 11.1; driver 30.0.15.1169; 1,983 MB graphics memory reported | Editor SystemInfo and graphics initialization log |
| Git and GitHub | Git 2.56.0.windows.4; GitHub remote named `origin`; `main` tracks `origin/main`. Test branch `test/unity-mcp`, local main and locally recorded origin/main pointed to `160039a` at audit | Local Git configuration and refs; live remote state and push authorization unverified |
| VS Code | 1.150.0; Unity extension 1.3.2, C# 11.10.7, C# Dev Kit 11.12.10. Workspace recommends the Unity extension and defines an **Attach to Unity** debugger profile | Installed extensions and local `.vscode/` configuration; debugger attachment untested |
| Codex | CLI 0.178.0-alpha.5; installed VS Code extension identifier `openai.chatgpt`, version 26.1212.42035 | CLI and local extension inventory |
| Python and uv | Python 3.14.2; uv and uvx 0.13.17, x86-64 Windows. Installed launchers were callable by full path; this audit shell did not resolve them on PATH | Executable version banners and prior server process inspection |
| Additional tools | .NET SDK 10.0.405; Node.js v26.13.1 | Local CLI version checks |
| MCP for Unity | Unity package and Python server 10.3.0; HTTP Local transport | Installed package metadata, server distribution metadata and live MCP queries |

## Integration configuration

- `Packages/manifest.json` declares `com.coplaydev.unity-mcp` from the CoplayDev Unity MCP repository, subdirectory `MCPForUnity`, ref `main`. The tested resolution in `Packages/packages-lock.json` is **81542a7e86292b5c4c21b1782c5af23b567f45ce**. Record the resolved revision when comparing environments.
- Unity's local server launcher used the process chain `uvx → uv → mcp-for-unity → Python`. Python serves the loopback HTTP listener. The Editor plug-in connects over WebSocket at `/hub/plugin`; Codex uses streamable HTTP at `/mcp`. These connections have separate readiness signals.
- Codex has the user-level skill **unity-mcp-orchestrator** at `~/.codex/skills/unity-mcp-skill/SKILL.md`. It supplies resource and tool workflows for the connected Editor.
- The following is the verified server entry in the user-level Codex configuration. It is documented here for reference.

```toml
[mcp_servers.unityMCP]
url = "http://127.0.0.1:8080/mcp"
```

Preserve `ProjectSettings/SceneTemplateSettings.json` as shared scene-template policy. A separate Step 8.14 commit is recommended; the file remains untracked pending approval.

## Daily startup and readiness

1. Open the repository workspace in VS Code and check the intended branch with `git status --short --branch`. Open Penebusan with Unity 2022.3.62f3. Allow asset import and compilation to settle.
2. Open the MCP for Unity panel. Use HTTP Local and start the local server if it is stopped. Connect the Editor session. If the launcher cannot find uvx, verify its installed executable before changing PATH or installing anything.
3. In Codex, select `unityMCP`. Read `mcpforunity://instances` and `mcpforunity://project/info`; verify the intended Editor and project. Read `mcpforunity://editor/state` for the active scene, Play Mode flags, compilation, pending domain reload and freshness.
4. Wait for a fresh state with `ready_for_tools=true` and no blockers. Read `mcpforunity://custom-tools`; the tested project registered 36 tools. Confirm a read-only request such as `read_console` succeeds. A listening HTTP port alone is insufficient to begin editing.
5. Use the manual Play button for runtime work while transition reliability remains open. Avoid sleep during active tests. Record the starting Console baseline.

## Shutdown and recovery

End Play Mode manually, verify all three Play Mode flags are false, save intended edits, and inspect Git changes. Finish pending MCP work before disconnecting the Editor session and stopping the local server through its normal controls. Close Unity after saving.

Following a reload or connection loss, first check the listener, registered instance, fresh Editor state and tool registration. Allow up to 60 seconds for recovery before diagnosing further. Read the affected object or scene before retrying a modifying command: a lost reply leaves its outcome unknown. If an automated stop fails, inspect the actual Play state and use the Editor's Play button when needed. If the endpoint has no listener, manually start the local server and reconnect the intended Editor. Inspect the project-local `Library/MCPForUnity/Logs/server-launch-8080.log` and Unity's `Editor.log` for persistent failures. Match session IDs and timestamps across logs; preserve the Console evidence. See the [known issues and development rules](known-issues.md).
