# Development workflow

F01–F10 approved: stable main, short-lived branches, Conventional Commits (feat/fix/refactor/docs/test/chore/perf), inspect status and diff, no force push or destructive operations without approval, test before merge, verify remote sync, evaluate LFS before large assets.

G01–G10 approved: owner controls design and gameplay acceptance; ChatGPT plans/reviews; Codex implements/verifies; MCP interacts with Editor. Read instructions, scope changes, no unapproved architecture changes or fabricated results, evidence and limitations required, human approval for destructive operations, update documentation.

H01–H13 approved: readiness, actual Editor state, postconditions, no blind retries, domain reload/reconnect, manual Play Mode preferred, avoid sleep, validate colliders, inspect console, isolate tests, monitor SUCCEEDED(hr), no speculative driver/engine changes, report incomplete operations.

I01–I08 approved: root AGENTS.md; English architecture docs; stable IDs; preserve Phase 8 docs; Google Docs review and approved Markdown reference; evidence required. Consolidated docs/architecture/{README.md,requirements.md,system-architecture.md,technical-standards.md,development-workflow.md,decision-register.md,validation-report.md}. AGENTS.md covers environment, architecture, folders, naming, coding, scenes/prefabs, MCP, Git, tests, approval and definition of done.

## Validation sequence

1. Verify baseline, branch, scene cleanliness and Console baseline.
2. Compare each change against the approved register and record setting changes.
3. Compile, inspect saved scenes and run isolated Edit Mode and Play Mode tests. Separate measured behavior from hypotheses and manual acceptance.
4. Inspect the full working tree, verify package and original-scene integrity, and report deviations or pending work. Phase 9.6 requires owner acceptance.
