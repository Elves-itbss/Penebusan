# Rafael animation pilot validation

The pilot runs in `Assets/_Game/Scenes/Combat/RafaelSpriteScaleTest.unity`. The existing Animator on Rafael’s visual child drives only the sprite reference. Facing still comes from combat, local Y remains zero, and the Animator has no root motion or gameplay events.

## VIS-004 and retained assets

During the original Play Mode trace, combat selected each jump pose, but the live controller exposed only Idle and Walk. The sprite therefore stayed on Idle throughout the jump. Rebuilding the missing states in the existing controller, saving, and reimporting restored the five Jump states. The post-fix runtime trace rendered Jump frames 01 through 05 and returned to Idle and Walk. Frame 00 remains imported for a future grounded anticipation state.

## RA-09–18 presentation

| Action | Visual timing source |
| --- | --- |
| Crouch, Guard | Brief entry and exit poses with frame 01 held while the combat stance persists |
| Light, Heavy, Kick, Throw | Authored startup, active, and recovery ticks. Impact frames are 02, 04, 02, and 03 respectively |
| Parry | Preparation during the unlocked parry window. Deflection and recovery follow a confirmed parry. A missed window returns to Guard |
| Hit reaction | Authoritative hitstun start and end ticks |
| KO, Victory | Authoritative KO or round win. One playback with a final-pose hold even when the combat clock stops |

The approved pack adds 60 sprites to the 20 Idle, Walk, and Jump sheet sprites. The original standalone Idle sprite remains available. Ten new clips share the existing controller. Phase poses are sampled when the selected frame changes, while KO and Victory play at presentation speed and respect explicit pause.

## RA-19 technical check

On 2026-12-21, a temporary Play Mode probe stepped the existing combat and Animator in the test scene and sampled the active clips and actual SpriteRenderer. All ten probe cases passed. Light displayed its impact frame at attack ages 8–10, Heavy at 18–21, Kick at 12–15, and Throw at 10–11. The probe also verified hitstun interruption, tier-gated parry, jump crossover facing, pause, and the final-frame hold after combat stopped. In the Grezh encounter, timeout victory played Victory, timeout loss did not play KO, and Next Round and Retry cleared the previous pose.

Unity resolved all 80 animation frames and all 17 Animator states and clips after reimport. The combat Edit Mode suite passed 37/37. The temporary probe was removed.

## Milestone acceptance

The owner accepted consolidated runtime testing for RA-01–19. The accepted integration runs in `RafaelSpriteScaleTest`. Production integration is pending, and VIS-005 is deferred cosmetic cleanup.
