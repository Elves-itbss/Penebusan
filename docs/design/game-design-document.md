# PENEBUSAN

## Game Design Document • Phase 10 • v1.1.0 — Approved • 19 December 2026

Status: APPROVED DESIGN BASELINE (v1.1.0 revision approved 2026-12-20) — 19 December 2026\. Owner approved GDD-01 through GDD-09 (9/9), without exceptions. \[S\] identifies Story Bible values, \[A\] prior architecture or owner decisions, and \[P\] approved initial design proposals, subject to playtesting and explicit deferrals. Separate execution approval is required. The Story Bible remains unchanged.

References: Story Bible \| [Approved architecture register](https://docs.google.com/document/d/1TxYIm9H0tMnr92m6h_oUlGJHizZuol2OcZOoPCQM41g/edit). In case of conflict, the explicit owner correction DQ-02 takes priority; the approved GDD resolves other ambiguities within its stated scope.

# 1\. Game vision and scope

\[S\] A single-player, side-view 2D fighting game with linear visual novel storytelling, set in a fictional dark-fantasy European village in the 1500s. Rafael, a retired Holy Guard general, seeks to reclaim sealed powers and atone for the consequences of taking the Tears of the Withered King Necklace. Combat mastery supports the emotional arc from vengeance to accountability. Target: Windows PC, keyboard.

\[A\] Initial scope: Story and Training, one playable character, twelve ordered duels across five stages, prologue and epilogue. Local two-player Versus and gamepad support are deferred. No EXP, inventory, online systems, branching story or mandatory voice acting. Story content remains authored in the Story Bible.

Core loop: Main Menu → Story → narrative → duel(s) → result → story/power recovery → checkpoint → next encounter → epilogue/credits → menu. Training exercises unlocked moves without changing story progress.

# 2\. Campaign and power progression

\[S\] Encounter order and HP below follow the Story Bible. Rounds for non-boss encounters are proposed for the first build; all ordinary bosses use best of three (first to two wins), 150 seconds per round.

| Stage / duel | Opponent HP | Rule / time | Reward / outcome |
| :---- | :---- | :---- | :---- |
| 1.1 Follower | 500 | 1 round / 150s \[P\] | Tutorial |
| 1.2 Grezh | 900 | Bo3 / 150s | Lv 1: Tangkisan Suci |
| 2.1 Follower | 500 | 1 round / 150s \[P\] | Parry tutorial |
| 2.2 Zlorath | 1500 | Scripted / 90s | Defeat advances; Lv 1 |
| 3.1 Guardian | 600 | 1 round / 150s \[P\] | \+30% HP |
| 3.2 Guardian | 600 | 1 round / 150s \[P\] | \+30% HP |
| 3.3 Desira | 1000 | Bo3 / 150s | Lv 2: Langkah Mikael |
| 4.1 Shadow | 1100 | Bo3 / 150s | Lv 3: Tebasan, Sayap |
| 5.1 Zlorath | 1000 | Bo3 / 150s | Lv 4: Pembersihan Pikiran |
| 5.2 Aldric | 1100 | Bo3 / 150s | Lv 5: Tekad Garda |
| 5.3 Morwen | 1400 | 1 round / 180s | Prime at 50% HP |
| 5.4 Mezoth | 1800 | 1 round / 240s | Finisher → epilogue |

\[S\] Prologue: Malam Tanpa Lonceng, no duel, Rafael's powers are sealed. Epilogue: necklace destroyed, family does not return, village recovers; credits and menu. Level is power recovery, not EXP or stage number. Max HP \= 800 \+ 40 × power level (0–5: 800, 840, 880, 920, 960, 1000). Prime Rafael: 1050 HP and \+20% damage.

\[A\] Godaan Kalung affects ONLY the NPC who seizes the necklace. Never Rafael. No Q bind, player ability, Holy Energy cost, cooldown, unlock/disable flag or player-triggered Shadow buff. \[P\] Until the story explicitly identifies seizure events and NPC effect details, represent the effect as narrative only. No implicit possession by Bayangan Rafael. Retain its repeat-move counter independently. Later design may add NPC-specific buffs only after approval.

# 3\. Combat controls and movement

\[P\] Adopt the final Story Bible control table, replacing contradictory earlier keys: A/D \= screen-left/right (automatic facing, so approach/retreat depends on side); W \= jump; S \= crouch; J/K/L \= light/heavy/kick; I \= throw; U held \= guard, fresh press \= parry only after unlock; O \= Tebasan Cahaya; S+O \= Sayap Mikael; P \= ultimate or context finisher; Q \= unassigned. Esc pause/move list; Space or left click advances dialogue only. Double-tap toward opponent \= Langkah Mikael after level 2 (12-tick input window proposed). No remapping for first slice.

\[P\] Arena prototype: 16 Unity units wide, ground at Y=0, fighter height \~2 units, walk 4 units/sec, retreat 3 units/sec, jump initial vertical speed 6.5 units/sec with gravity −9.81, dash speed 9 units/sec for 10 ticks. Solid fighter bodies and arena boundaries; no walking through opponent, airborne crossover allowed if bodies do not overlap. Facing updates when not committed to an attack. Camera frames both fighters. These are graybox tuning values, not art scale commitments.

\[P\] Combat ranges in units measured from fighter origins: light 1.3, heavy 1.5, kick 1.6, throw 0.9, special slash/launcher 4, ultimate up to 16 across arena. This is a gameplay-scale interpretation of 25/100 meters, not literal real-world meters. Hitbox overlap must also be valid. Crouch is a movement state; no high/low matchup system in first slice.

# 4\. Move list and frame data

At the approved 60 Hz simulation rate, one tick \= 1/60 s. Startup / active / recovery values are in ticks. The approved moveset and controls remain in effect. Rafael Heavy Attack uses the v1.1.0 base damage of 60. No cancel system beyond explicit combo routes.

| Move / input \[P\] | Damage | Startup/active/recovery | Unlock | Energy \[P\] |
| :---- | :---- | :---- | :---- | :---- |
| Light / J | 40 | 8 / 3 / 12 | Start | 0 |
| Heavy / K | 60 | 18 / 4 / 24 | Start | 0 |
| Kick / L | 60 | 12 / 4 / 18 | Start | 0 |
| Throw / I | 120 | 10 / 2 / 30 | Start | 0 |
| Parry / U | 0 | 8 window; 30 stun | Lv 1 | 0 |
| Dash / toward ×2 | 0 | 10 duration | Lv 2 | 0 |
| Tebasan / O | 110 | 16 / 6 / 24 | Lv 3 | 25 |
| Sayap / S+O | 130 | 12 / 6 / 28 | Lv 3 | 35 |
| Penghakiman / P | 320 | 20 / 8 / 40 | Prime | 75 |

\[P\] K uses Heavy Attack timing 18/4/24; W jump itself does not deal damage. Basic J → J → J uses a buffered next attack after recovery (no guaranteed combo until tested); advanced J → W → aerial L, with aerial L using kick data. I remains throw, not a jump modifier. Begin with a six-tick input buffer and a 12-tick combo continuation window; later tune hitstun and tracking. No extra cancel routes without approval.

# 5\. Combat resolution and resource rules

\[S\] Holy Energy 0–100; \+10 per landed hit, \+5 when taking a hit; guard chip 10%; throws bypass guard; Tangkisan Suci has an 8-tick parry window and stuns the attacker 30 ticks; Tekad Garda removes chip. \[P\] Initially start each round at zero energy; successful full-damage hit/throw awards both sides as applicable; blocked hits, parries, chip and environmental contacts grant no energy. Clamp resources to valid bounds. Reserve energy at action start, reject insufficient funds with feedback.

\[P\] First slice: guard active on U hold when actionable; fresh U press after unlock opens one parry window, no retrigger until release; failed parry becomes normal guard if held. Parry only blocks eligible direct attacks, with throws excluded. Provisional hitstun 16 ticks light, 22 heavy, 18 kick, 24 throw, 30 specials; blockstun 10 ticks. Attack hits a target once per move instance unless explicitly multi-hit. Whole HP damage rounded to nearest integer; chip minimum 1 on positive damage unless immune. Double KO favors opponent (proposed). Pause freezes simulation, round timer, buffs and AI.

\[S\] Ordinary timeout: higher HP percentage wins; ties opponent. \[P\] Normal rounds reset HP, Holy Energy, temporary statuses and positions. Ordinary non-boss: one 150-second round, retry on loss; Stage 3 HP carryover overrides round reset as defined below. Loss retries current encounter without losing unlocked powers.

# 6\. Opponents and encounter-specific rules

## Stage 1 — Desa yang Membara

\[S\] Pengikut Morwen: aggressive tutorial enemy; teach walking, jumping, crouching, attacks, blocking and throws. Grezh: Retak Guard gains a stack on each connected attack including blocked hits, maximum 5, 3 seconds; each stack adds 10% chip and fifth breaks guard, stuns 40 ticks; warning at three stacks. \[P\] Treat adds as percentage points: base 10%, then 20–50% for 1–4 prior stacks; blocked fifth hit uses fourth-stack chip, then breaks guard and clears stacks. Refresh shared 180-tick expiry on each stack; no stacking when whiffed. No parry tutorial until victory unlocks Tangkisan Suci; teach evasion instead. Shield-energy reference in opponent table is subsumed by Retak Guard unless a separate shield is approved.

## Stage 2 — Kapel Garda Suci

\[S\] Follower teaches parry; Zlorath scripted defeat has 1500 HP and 90 seconds, no retry/progression unlock. Bisikan Hampa slows movement and attack speed for 3 seconds every 15 seconds. A successful parry clears it. Slow magnitude is deferred. \[P\] Prevent Zlorath from dropping below 1 HP in this scripted duel; only Rafael KO or time expiry produces narrative defeat, then save. Stage 5 version is winnable.

## Stage 3 — Rawa Berkabut

\[S\] Two guardians then Desira. After each guardian, recover 30% HP only. Desira keeps distance, fog and directional interference every 10 seconds; parry clears fog briefly. \[P\] Each guardian is one round, 150 seconds; recovery \= \+30% of Rafael maximum HP (clamped), including before Desira. Retry from saved encounter-entry HP; Desira's later rounds use its entry HP to honor carryover. Fog note is telegraphed, 2-second movement pull toward Desira unless parried, with 3-second fog clear on successful parry. Do not forcibly reverse controls here.

## Stage 4 — Ruang Cermin

\[S\] Bayangan Rafael copies available moves and counters after three repetitions. \[P\] Third consecutive same completed attack triggers one telegraphed counter opportunity; different move resets history. Mirror does not possess the necklace automatically, so no Godaan Kalung-triggered stack or regeneration from Rafael. An attack-speed increase is planned after Stage 4. Its magnitude is deferred.

## Stage 5 — Kastil dan Altar Morwen

\[S\] Zlorath rematch uses slower AI, grants Pembersihan Pikiran, which provides immunity to Bisikan Hampa. Aldric raises two corpses on round start and every 20 seconds, contact 40 damage, one strike destroys, Tebasan Cahaya clears all; victory grants chip immunity. \[P\] Each corpse damages once and despawns on contact, existing summons cleared at round end. Simultaneous corpse hits evaluated individually.

\[S\] Morwen (180s, one round) uses projectiles, teleport and healing life drain. At ≤50% HP, trigger prime transformation once: Rafael refills to 1050 HP, energy 100, \+20% damage, P unlocked; Morwen becomes more aggressive. \[P\] Pause simulation during cutscene; preserve Morwen's remaining HP; prevent skipping phase on a threshold-crossing hit. Morwen KO after transformation is victory; Rafael KO retries from pre-prime duel start. Timeout follows ordinary HP% rule except Morwen must be defeated to advance: proposed timeout retry if Morwen still alive.

\[S\] Mezoth (240s, one round) drains 10 energy per landed attack, heals 50% of damage dealt. Mikael Gauge 0–100, \+8 per landed attack, no blocked gain, decay 5/sec after 3 seconds of inactivity. Full gauge activates sword 10s, doubles damage and disables drain. P finisher valid below 35% HP while sword active; if sword expires first, gauge resets and boss heals 5% max HP. Rafael KO or Mezoth encounter timeout triggers retry of that encounter. \[P\] Inactivity counts from last landed hit; while sword active, gauge locked, drain/heal effect fully disabled; heal capped at max. Mezoth cannot drop below 1 HP except valid finisher impact; P otherwise uses normal ultimate if unlocked and funded. Finisher costs no Holy Energy and requires hit within 4-unit range. At 120s elapsed reduce Mezoth incoming damage mitigation from proposed 20% to 0%; no other hidden defense rule. Revisit balance and exact defense model before Stage 5 implementation.

# 7\. AI, presentation and persistence

\[S\] Enemies approach when outside range then attack/guard. \[P\] First prototype AI uses shared fighter commands and a seeded, configurable decision cadence: follower 0.6s, Grezh 0.5s; later stages can tune toward 0.25s, rematch Zlorath deliberately 0.7s. Attack only when in valid range/actionable, brief telegraphs, no frame-perfect input reading. No exhaustive behavior framework. Boss action values not specified remain deferred except first-slice graybox tuning.

\[A\] UI 1920×1080 reference, 16:9. HUD: HP both sides, timer, round markers, Holy Energy, recovered-power icons, Grezh stacks; Mikael Gauge only for Mezoth. Result/retry panel; pause with move list; VN speaker, portrait, background, text and advance prompt. Main menu New Story / Continue (if valid save) / Training / Settings / Exit. \[P\] Minimum test resolution 1280×720, target 60 rendered FPS subject to real profiling on the user's MX330/8GB laptop; no benchmark claimed.

\[A\] Reusable Combat and Narrative scenes, Training dedicated. Configurable arena and fighter assets, simulation-driven animation; placeholder sprites/UI/SFX first. Art direction original dark fantasy: ruined village, chapel, foggy swamp, mirror chamber, castle, altar; original character silhouettes, low-overhead sprites and effects. Final asset dimensions/PPU, art style, animation sheets, music and boss-specific tuning to be approved separately. No proprietary assets.

\[A\] Local versioned JSON progress, save automatically after boss resolution and Stage 5 encounter checkpoints. \[P\] Save after scripted defeat; first campaign start creates initial checkpoint. On successful non-boss duel save encounter entry (including carryover HP) so retry/resume starts there; do not save during active round. Record completed steps, next encounter ID, power tier, unlocks/prime, entry HP where applicable, schema version and completion flag; no mid-fight state. New Story replaces progress only after confirmation. Training is available after initial campaign start, uses unlocked moves and unlimited HP, never changes save or unlocks. After epilogue unlocks remain. Define corruption recovery tests before release.

## Approved storyline asset inventory (v1.1.0)

Rafael has carried the dormant Mikael Holy Sword. The following entries specify required visuals.

| Asset | Required visuals |
| --- | --- |
| Mikael Holy Sword | Dormant, awakened, and prime forms |
| The Dual Slayer Blade | Paired swords |
| Oceanic Strings | Wide-string guitar |
| Virulent Greed | Curved serrated cleaver and meat fork |
| Aldric | Holy Guard Sword |
| Morwen follower | Sword and torch |
| Tears of the Withered King Necklace | Necklace |

Canonical names: **Zlorath (Void Binder)**, **Mezoth (Abyssal Butcher)**, and **Desira (The Sinister Siren)**.

# 8\. Delivery plan and Stage 1 acceptance

Phase 9 foundation is complete per Codex report: commit 7f91ed28ffecf8d7a1cee74f701bbd5d3d97b3cc; five scenes, Bootstrap → MainMenu, 60 Hz setting, four Edit Mode and one Play Mode tests passed; main synchronized at that point. No production combat built. Retain Unity 2022.3.62f3, Built-in, legacy input and existing packages. The GDD does not reauthorize architecture changes.

Approved implementation batches (subject to separate execution approval): 1\) Combat graybox — movement, facing, input, timing, health, hitboxes, guard/throw, tiny training test; 2\) Stage 1 encounters — AI, HUD, rounds, Retak Guard, unlock and retry/checkpoint; 3\) Vertical slice integration — prologue/tutorial narrative, boss outcome, save/load, Training and menu flow, placeholder audio/visual feedback. Test and review each batch; do not implement stages 2–5 or final assets until slice accepted.

Acceptance: consistent 60 Hz tick timing; keyboard commands and facing correct; bounded movement/jump/crouch; no duplicate hits; throw/guard/chip/parry gates correct; combat timer/pause/retry work; follower and Grezh beatable; Grezh stacks and expiry verified; parry only unlocks after victory; unlock persists through save/load and reflects in Training; narrative flows in order; no unexpected missing references, compilation errors or unrelated Git diffs. Record manual play and test results, not just component existence. Known MCP reconnect and SUCCEEDED(hr) issues remain; prefer manual Play Mode, fresh readiness before writes, compact evidence only.

# 9\. Owner approval record

Owner decision: “approve all”, 19 December 2026\. All nine items below are APPROVED. No exceptions. Balance tuning and explicit deferrals remain in effect. The first implementation prompt will cover only the approved graybox batch.

- [ ] GDD-01 — APPROVED: Adopt scope, 12 encounters, power stages and original Story Bible narrative; DQ-07 canonical names Zlorath and Mezoth (Abyssal Butcher).
- [ ] GDD-02 — APPROVED: DQ-01/03/04/10 controls, heavy interpretation, combo inputs, movement/ranges, frame data and special costs; Q unassigned.
- [ ] GDD-03 — APPROVED: Combat resolution: resource awards, guard/parry, hitstun/blockstun, round reset, pause, timeout and non-boss round rules.
- [ ] GDD-04 — APPROVED: DQ-02 NPC-only correction stays locked; proposed narrative-only handling until NPC seizure and effect details are authored; no Rafael necklace system.
- [ ] GDD-05 — APPROVED: Stage 1 Grezh stacks/chip/expiry/guard break; follower tutorial, no parry until reward; prototype AI cadence.
- [ ] GDD-06 — APPROVED: DQ-06/09 Stage 2 scripted loss and Bisikan Hampa (effect revised in v1.1.0); Stage 3 carryover and fog; Stage 4 counter and deferred attack-speed modifier.
- [ ] GDD-07 — APPROVED: DQ-05 Stage 5 Aldric, Morwen transformation/timeout, Mezoth weakness, sword gauge and finisher rules; future boss-specific balancing deferred.
- [ ] GDD-08 — APPROVED: Checkpoint boundaries, retry semantics, Training access and persistence; proposed resolution/performance tests and UI scope (DQ-09/10/11).
- [ ] GDD-09 — APPROVED: Three implementation batches, Stage 1 vertical slice first, placeholder assets and acceptance criteria; no further gameplay or Git changes without separate execution approval.

Explicit deferrals: NPC possession effect details, Bisikan Hampa slow magnitude, post-Stage 4 attack-speed increase magnitude, later enemy tuning, remaining art specifications beyond the approved asset inventory, full input remapping/gamepad/Versus, minimum supported hardware and measured input latency. Approval of this baseline does not certify balance or performance.
