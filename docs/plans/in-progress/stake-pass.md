# Stake pass — three reads before the release

**Status:** now · presentation · updated 2026-12-02 — U1's job 4 is pinned to seed 158 and baked
(window `0.166` vs `0.080`; `ShippedJobs_MeetTheContract` green in the bake checkout); then play 01_04
and 01_05. 01_05 still reads `0.015` and rescans if it plays as precision. U2 (the exit label) and U3
(the job 3 stars) are in, their rows on the sheet; their headset checks remain.

**Bakes:** off the editor — U1 ([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor),
`docs/tools/bake.ps1`).

**Related:** [plans board](../README.md) · [core loop](../../design/core-loop.md) §3 ·
[progression](../../design/systems/progression.md) · [the cube](../../design/systems/cube.md) §Rules ·
[story arc](../../solutions/narrative/story-arc.md)

## Goal

Chapter 1 teaches without friction: the move lesson reads as "choose where", a player who is stuck
finds the way back, and the stake arrives as a moment, not a surprise.

## Decisions

- **The per-job bar stays the only fail.** A run-wide entropy bar punishes learning, double-counts
  stars and says the sum the lore keeps unspoken ([lore](../../design/world/lore.md) §Episodes).
- **Reset is exit and re-enter.** The shipped game has no reset control: the only `RequestReset`
  caller is the lab panel (`PuzzleLabPanel.cs:54`). The ways back are the fail's automatic restart and
  exit → re-enter; U2 labels the existing exit prompt, it does not add a control.
- **No reset button (2026-12-01).** Re-entering is already a cheap reset: the exit returns to the map
  on the same job (`MapReturn(puzzle)`), the field rebuilds fresh, and Jim's intro does not replay in
  the session (`PuzzleStartState.FirstIntro`). What is missing is knowing that it resets. A button
  would add a hand-tracked target to a minimal field that a mid-pinch hand can hit, wiping a good
  attempt, and needs an authored prefab, field-relative placement and a headset check; it would only
  help the player who is stuck but has not failed, since a budget fail already restarts. Say
  "re-enter", never "relaunch" (it reads as restarting the app or relaunching the ship). A button
  comes back only if the headset check shows players still stuck with the prompt in.
- **Job 3 turns on the stars, not the limit.** Job 1 is the only no-fail job; the fail is live at job 2
  (`01_02 NoFail = false`) and `01_03` is the first `NoGrade = false`. The entropy bar is always shown;
  only the stars and their notches unlock at job 3.
- **The field read is validated** (2026-12-01); no fix for it.
- **Cut from this pass:** spend-as-strain (the strain readout already drives the cube zones and the
  field hum), the map brightness ledger (nodes show stars; the late tally carries the weight), the
  run total as an audit (the script pass's auditor line carries it), and the chapter 2 reads (already
  on the board §Open tails). The bend provenance cues moved to
  [ideas](../../ideas/bend-provenance.md).

## Units

**Landed 2026-12-01:** U2's exit-prompt label and U3's manual and `level_01_03_init_03` are in;
`level_01_03_init_03.mp3` is in `StreamingAssets` and waits on the headset read. U1's pin and bake
are in.

### U1 — retune job 4 (off the editor)

- Job 4 asks for too fine a touch, so it reads as precision, not placement
  ([progression](../../design/systems/progression.md) §The learning path). Its stored answer's window
  is `0.080` (`Assets/_Game/Features/PuzzleCreator/Answers/01_04.asset:23`), narrow next to 02_07's
  `0.397` and 03_03's `0.245`. Rescan for a seed with a wider window — aim for `≥0.15` — and pin it;
  optionally raise `MinStartDistance` so the move stays visible.
- **Scan 2026-12-01 (seeds 79–278, 200 seeds; `../our_space_bake/Logs/bake-01_04.txt`):** 3 pass.
  **Seed 158** has window `0.166` (scale `0.297`, start `0.300`), double today's `0.080`; seed 208 also
  has `0.166` but a `0.568` scale delta. Pin 158.
- **Baked 2026-12-01:** seed 158 is in this checkout; the answer and `Job_01_04_Puzzle.asset` are
  baked, and `ShippedJobs_MeetTheContract` passed in `../our_space_bake`.
- The contract has no budget or tolerance field (`PuzzleJobContract.cs:32-38`); do not touch
  `entropyBudget`, which is derived and only moves the star bar ([jobs](../../design/jobs.md):106-107).
  Swap the field (8-planet `Spiral` → simpler) only if a wider window still plays fiddly.
- Pin the seed in the contract, bake on `bake`, run `ShippedJobs_MeetTheContract`; the chapter listing
  is unchanged (job 4 is already listed), so this is pin + bake, not a new-slot three-commit flow.
- **Also check 01_05 (2026-12-01).** Its stored window is `0.015` (`Answers/01_05.asset`), tighter
  than job 4's and under U2's `0.02` pass rule in [freelance launch](freelance-launch.md). Play it in
  the same headset session; if it reads as precision too, rescan it the same way (aim `≥ 0.15`, keep
  two zones and `Translatable`). Its slot is listed, so it is pin + bake too.
- Exit: a first-time player solves it by choosing where to put the cube, on the headset, and the
  answer's window is wider than `0.080`; 01_05 is played and either passes or is rescanned.

### U2 — reset is found

- There is no undo ([the cube](../../design/systems/cube.md) §Rules), and the shipped game has no
  reset control: the only `RequestReset` caller is the lab panel
  (`Assets/_Game/Features/Puzzles/Views/Lab/PuzzleLabPanel.cs:54`). The ways back are the fail's
  automatic restart (`PuzzleCompleteState.cs:118` → `PuzzleStartState.cs:39-46`) and exit → re-enter,
  which restarts the field (`PuzzleEditionState.cs:143-152`).
- **Labelled 2026-12-01, ahead of the check:** `gesture_prompt_exit` (Global) now reads *"> TWO
  PINCHES TOGETHER TO EXIT. RE-ENTER TO RESET."* It wraps to two lines; `GesturePromptPanel` grows
  its frame and leader downward to fit a wrapped caption (2026-12-01), so captions are not held to
  one line. The after-first-fail `ShowAlways` already surfaces it
  (`PuzzleEditionState.cs:53-54`); no new gesture or control. Mirror the `Global_en` change to the line
  sheet.
- Watch a first-time player stuck on a bad edit: do they connect the exit prompt with a restart?
  Fallback: a reset button only if the headset check fails with the prompt in (see Decisions).
- Exit: the headset check is done and either the exit path reads as reset or the prompt is in.

### U3 — the stars turn on at job 3

- Job 1 is the only no-fail job; a budget fail is live at job 2 (`01_02 NoFail = false`) and `01_03`
  is the first `NoGrade = false` (`PuzzleJobContracts.cs:22,29`). The entropy bar is always shown; only
  the stars and their notches unlock at job 3 (`FieldEdgeMeter.cs:115`,
  `FieldEdgeMeterView.cs:60-66`). Mark the **stars**, not the limit.
- The manual carries the rule (Jim never explains the mechanic,
  [jobs](../../design/jobs.md):255): change `level_01_03_init_manual_entry` to *"Shrink a world to
  widen the door. Stars are the entropy left."* (61 characters). It replaces *"Residents are not
  notified"*, which the pass loses.
- Add one Jim beat, `level_01_03_init_03`: *"They paid in advance. Nobody pays in advance."*
- Coordinate with the script pass: same `Levels_en`, sheet mirror, and a clip and `TableDownloader`
  entry for `level_01_03_init_03`; the manual is on-screen, no clip.
- Exit: the manual, line and clip in; on the headset the stars read as new before the first pinch.

## Hand-off — clip and sheet rows

- Clip: `level_01_03_init_03.mp3` is in `Assets/StreamingAssets`; confirm it plays the line on the
  headset.
- `Levels_en`: `level_01_03_init_manual_entry` = *"Shrink a world to widen the door. Stars are the
  entropy left."*; new `level_01_03_init_03` = *"They paid in advance. Nobody pays in advance."*
- `Global_en`: `gesture_prompt_exit` = *"> TWO PINCHES TOGETHER TO EXIT. RE-ENTER TO RESET."*
- Mirror the three rows to the line sheet before the next sync; the manual and prompt are on-screen
  and need no clip.

## Rejected, for the record

- A hard global entropy budget, and a live total bar.
- A per-zone cue (the field is continuous).
- Reactive mid-solve hints (the manual and job card are the help,
  [lore](../../design/world/lore.md) §The tech team).
