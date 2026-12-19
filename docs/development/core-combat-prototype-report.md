# Core Combat Prototype Validation

## Acceptance

Owner acceptance granted after manual gameplay testing. The prototype remains uncommitted until this finalization step.

## Automated validation

The Unity Edit Mode combat suite passed all 17 tests. Coverage includes 60 Hz movement and timing, jump and crossover, crouch hurtboxes, light/heavy/kick/throw damage and active frames, single-hit resolution, six-tick buffering, guard chip, throw bypass, stun recovery, KO stop, and arena bounds.

Owner reported that all five CBT-001 regression retests passed.

## CBT-001

Closed as **no defect reproduced**. Automated rapid repeated and mixed attack tests showed simulation ticks continuing while both fighters were alive and stopping after KO. The original reported incident was not reproduced or otherwise confirmed.

## Limitations

- Manual input, visual presentation, and gameplay feel were accepted by the owner, but are not automated input simulation.
- Parry, dash, special moves, opponent AI, progression, save/load, and narrative are outside this prototype.
- No performance profiling or broad platform validation was performed.
- Combat remains a graybox prototype using placeholder art and a minimal HUD.
