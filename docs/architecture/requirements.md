# Approved requirements

The 85 functional and 14 non-functional requirements describe project scope. Priority labels are planning guidance. Detailed balance and unspecified design choices remain open.

- CORE-01 — Game Flow System [C]: Coordinate overall game flow.
- CORE-02 — Game State System [C]: Represent current game state.
- CORE-03 — Scene Management [C]: Coordinate scene transitions.
- CORE-04 — Stage Management [C]: Coordinate stage lifecycle.
- CORE-05 — Input Management [C]: Route player input.
- CORE-06 — Pause System [H]: Pause and resume.
- CORE-07 — Save and Load [H]: Persist progress.
- CORE-08 — Settings System [H]: Manage player settings.
- CBT-01 — Fighter Controller [C]: Coordinate fighter behavior.
- CBT-02 — Movement System [C]: Move fighters.
- CBT-03 — Attack System [C]: Execute attacks.
- CBT-04 — Hitbox System [C]: Represent attack areas.
- CBT-05 — Hurtbox System [C]: Represent vulnerable areas.
- CBT-06 — Damage System [C]: Resolve damage.
- CBT-07 — Health System [C]: Track fighter health.
- CBT-08 — Defense System [H]: Resolve defensive actions.
- CBT-09 — Combat State Machine [C]: Control combat states.
- CBT-10 — Ability System [C]: Execute special abilities.
- CBT-11 — Enemy AI [C]: Control opponents.
- CBT-12 — Battle Management [C]: Coordinate battle lifecycle.
- CBT-13 — Combat Animation [C]: Synchronize actions and animation.
- CBT-14 — Combat Feedback [H]: Provide hit and action feedback.
- CBT-15 — Arena Boundaries [C]: Constrain combat area.
- NAR-01 — Dialogue System [C]: Present conversations.
- NAR-02 — Dialogue Data [C]: Store dialogue content.
- NAR-03 — Character Portrait [H]: Present characters.
- NAR-04 — Narrative Sequencing [C]: Order story sequences.
- NAR-05 — Dialogue Presentation [C]: Display speaker, text and background.
- NAR-06 — Narrative Events [H]: Trigger story events.
- NAR-07 — Story Progression [C]: Advance story.
- NAR-08 — Cutscene System [H]: Present narrative scenes.
- NAR-09 — Narrative–Combat Transition [C]: Switch narrative and combat.
- PRG-01 — Stage Progression [C]: Advance stages.
- PRG-02 — Ability Unlock [C]: Unlock story abilities.
- PRG-03 — Progress Tracking [H]: Track player progress.
- PRG-04 — Stage Completion [C]: Record completed stages.
- PRG-05 — Narrative Progress [C]: Track story position.
- UI-01 — Main Menu [N]: Provide initial navigation.
- UI-02 — Combat HUD [N]: Display combat information.
- UI-03 — Dialogue UI [N]: Present visual novel interface.
- UI-04 — Pause Menu [N]: Provide pause controls.
- UI-05 — Settings Menu [N]: Expose settings.
- UI-06 — Battle Result UI [N]: Display battle results.
- UI-07 — Loading and Transition [N]: Communicate transitions.
- UI-08 — Credits [N]: Display credits.
- UI-09 — Game Over UI [N]: Present defeat.
- UI-10 — Ability Unlock UI [N]: Communicate new abilities.
- AUD-01 — Audio Management [N]: Coordinate audio.
- AUD-02 — Music System [N]: Play music.
- AUD-03 — Sound Effect System [N]: Play combat and UI sounds.
- AUD-04 — Ambient Audio [N]: Present environmental audio.
- AUD-05 — Audio Settings [N]: Control volume.
- VIS-01 — Camera System [N]: Frame combat.
- VIS-02 — Animation System [N]: Present character motion.
- VIS-03 — Visual Effects [N]: Present action effects.
- VIS-04 — Screen Transition [N]: Present visual transitions.
- VIS-05 — Environment Presentation [N]: Display arenas and backgrounds.
- NFR-01 — Performance: target 60 FPS; benchmark conditions and hardware to be agreed.
- NFR-02 — Compatibility: proposed Windows PC build.
- NFR-03 — Maintainability: readable, modular C#.
- NFR-04 — Extensibility: support additional stages and abilities without unnecessary duplication.
- NFR-05 — Reliability: consistent game flow and combat.
- NFR-06 — Responsiveness: responsive input; measurable latency target pending.
- NFR-07 — Testability: isolate logic where useful and verify behavior.
- NFR-08 — Asset Portability: avoid absolute local paths.
- NFR-09 — Data Integrity: preserve valid progress across save/load.
- NFR-10 — Version Control: traceable scoped changes.
- NFR-11 — Documentation: record decisions and verification.
- NFR-12 — AI Compatibility: clear project structure and agent rules.
- NFR-13 — Dependency Management: justify new packages.
- NFR-14 — Recovery: restore project from repository with required dependencies.
- CORE-09 — Game Mode Management: Story and Training; future local Versus. Status: APPROVED; priority: Critical.
- CORE-10 — Encounter Sequencing: ordered encounters within stages. Status: APPROVED; priority: Critical.
- CORE-11 — Checkpoint Management: boss and encounter recovery. Status: APPROVED; priority: Critical.
- CBT-16 — Combat Timing: consistent 60-frame calculation. Status: APPROVED; priority: Critical.
- CBT-17 — Frame Data Management: startup, active, recovery and timing windows. Status: APPROVED; priority: Critical.
- CBT-18 — Input Buffering: proposed responsive input handling. Status: APPROVED; priority: Critical.
- CBT-19 — Combo Recognition: sequence and chord recognition. Status: APPROVED; priority: Critical.
- CBT-20 — Combat Resource Management: Holy Energy, Mikael Gauge and stacks. Status: APPROVED; priority: Critical.
- CBT-21 — Status Effect Management: stun, slow, control reversal and modifiers. Status: APPROVED; priority: Critical.
- CBT-22 — Round Management: configurable round rules. Status: APPROVED; priority: Critical.
- CBT-23 — Battle Timer: encounter-specific duration. Status: APPROVED; priority: Critical.
- CBT-24 — Battle Outcome Evaluation: normal and special victory/defeat. Status: APPROVED; priority: Critical.
- CBT-25 — Boss Phase Management: condition-driven transitions. Status: APPROVED; priority: Critical.
- CBT-26 — Projectile Management: ranged attacks. Status: APPROVED; priority: Critical.
- CBT-27 — Auxiliary Entity Management: summoned corpses and hazards. Status: APPROVED; priority: Critical.
- CBT-28 — Fighter Facing: automatic opponent-facing. Status: APPROVED; priority: Critical.
- CBT-29 — Guard Management: chip, guard stacks and guard break. Status: APPROVED; priority: Critical.
- CBT-30 — Combat Action History: combo and repeated-action tracking. Status: APPROVED; priority: Critical.
- NAR-10 — Scripted Battle Outcomes: narrative defeat without retry. Status: APPROVED; priority: Critical.
- PRG-06 — Stat Progression: story-driven HP and damage. Status: APPROVED; priority: Critical.
- PRG-07 — Ability Availability: unlock, disable and conditional availability. Status: APPROVED; priority: Critical.
- PRG-08 — Transformation State: weakened and prime Rafael. Status: APPROVED; priority: Critical.
- UI-11 — Combat Resource HUD: energy, gauge and ability icons. Status: APPROVED; priority: High.
- UI-12 — Round and Timer HUD: round markers and timer. Status: APPROVED; priority: High.
- UI-13 — Move List: pause and available controls. Status: APPROVED; priority: High.
- UI-14 — Training Interface: unlocked moves and unlimited HP. Status: APPROVED; priority: High.
- VIS-06 — Arena Effects: fog and mirror effects. Status: APPROVED; priority: High.
- VIS-07 — Transformation Presentation: prime transformation and sword effects. Status: APPROVED; priority: High.

## Campaign context

Story Bible progression: Grezh → power level 1, Tangkisan Suci; Stage 2 scripted defeat → no unlock; Desira → level 2, Langkah Mikael; Bayangan Rafael → level 3, Tebasan Cahaya and Sayap Mikael, Godaan Kalung excluded from Rafael’s abilities; Stage 5 Zlorath → level 4, Pembersihan Pikiran; Aldric → level 5, Tekad Garda; Morwen at 50% HP → prime form and Penghakiman Mikael; Mezoth → encounter-specific Mikael Holy Sword. Power level is not stage number or EXP. Source specifies initial HP 800, +40 per power level, prime HP 1050 and +20% damage. Numerical design remains subject to owner review.

Prologue: cinematic, no duel. Stage 1: Pengikut Morwen → Grezh. Stage 2: Pengikut Morwen → Zlorath (scripted defeat). Stage 3: two Monster Penjaga Rawa → Desira. Stage 4: Bayangan Rafael. Stage 5: Zlorath → Aldric → Morwen → Mezoth. Epilogue: visual novel, credits, menu; Training retains unlocked moves. Total: 12 planned combat encounters. A stage is not necessarily a Unity scene.

Regular bosses: best of three, 150 seconds per round; timeout uses HP percentage, ties favor opponent. Stage 2 Zlorath: 90 seconds, forced narrative defeat without game over or retry. Stage 3: 30% HP recovery after each guardian duel; exact recovery basis to confirm. Morwen: one 180-second round, prime transformation at 50% boss HP, more aggressive second phase. Mezoth: one 240-second round, special finishing condition; timeout or player KO retries encounter. Ordinary defeat retries current battle without losing recovered powers.

## Design questions and corrections

Q remains unassigned unless separately specified. Godaan Kalung belongs exclusively to the NPC that seizes the necklace; Rafael has no corresponding input, resource, cooldown or progression. Detailed NPC effects remain open.

DQ-01: Controls conflict between move table, arrow-key movement and final control table. Candidate final mapping A/D movement, W jump, S crouch, J/K/L attacks, I throw, U block/parry, O and S+O specials, P ultimate, Esc pause, Space/click dialogue. Confirm combos and directional semantics.

DQ-02 — RESOLVED / APPROVED WITH REVISION: Godaan Kalung affects only the NPC that seizes the necklace, never the player. No player input binding, Holy Energy cost, cooldown or ability progression. Integrate through NPC-specific behavior, status effects and narrative events (CORE-05, CBT-10, CBT-11, CBT-21, NAR-06, PRG-07, AD-10, AD-25). Exact NPC effects remain unspecified.

DQ-03: Lompat has damage 90 and attack frame data; clarify jump versus aerial attack.

DQ-04: Ability ranges 25/100 meters require arena scale and Unity-unit mapping.

DQ-05: Mezoth HP reaching zero without finisher, defense weakening after 120 seconds and exact finisher conditions need clarification.

DQ-06: Bisikan Hampa: reversed controls versus slow and reduced damage; confirm combined or separate effects.

DQ-07: Standardize Zlorath/Zolrath, Abyssal Butcher spelling and necklace/mirror mechanic terminology.

DQ-08: Story Bible references untested Unity 6 sample code; retain verified Unity 2022.3.62f3 baseline as approved policy. Full sample code not available in extracted text; compatibility unverified.

DQ-09: Confirm ordinary non-boss round counts, checkpoint after scripted defeat, HP recovery basis and retry/reset semantics.

DQ-10: Confirm special energy costs, heavy/light move frame data, training access timing, and post-Stage 4 attack-speed increase.

DQ-11: Confirm rendering target, resolution/aspect ratio, minimum hardware and input remapping; these are not all specified by Story Bible.
