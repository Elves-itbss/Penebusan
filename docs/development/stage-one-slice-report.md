# Stage 1 vertical slice validation

Phase 12.4 connects Bootstrap, Main Menu, Narrative, Combat, and Training. The campaign writes checkpoints on initial entry, Pengikut victory, and Grezh encounter victory. Continue replays the lead-in for the saved encounter or the conclusion for a completed Stage 1. A lost fight can be retried from the same encounter.

The narrative uses temporary Indonesian narration adapted from the [Penebusan Story Bible](https://docs.google.com/document/d/1BCv83J44ST4vh_eu7Nmy1i4f55CtC_BaNAQbHj2f8kA/edit). Its portrait and background cards are placeholders. The approved GDD remains authoritative for combat and controls.

## Validation

- Unity Edit Mode: 45 passed, including 37 combat regressions and save tests for checkpoint validation, backup recovery, overwrite confirmation, and progression reload.
- Unity Play Mode: 3 passed. Bootstrap-to-Stage 1 campaign flow, menu gates, narrative transitions, retry, Pengikut and Grezh victories, save reload in a fresh campaign session, and Training both before and after the parry unlock were verified. The end-to-end test passed again after the narrative update.
- Owner Editor testing: accepted. Standalone build: Windows x86-64 development player succeeded at 98.33 MB, with zero reported build warnings or errors.
- Automated tests used temporary save directories and invoked UI actions directly. Individual standalone test results were not confirmed.

The slice ends after Grezh. The sandbox combat scenes remain available for isolation tests. Standalone launch, keyboard and mouse input, save behavior across an application restart, and overall gameplay feel still require owner verification in the built player.
