# Freelance — the board opens early

**Status:** now · flow · updated 2026-12-01 — U1–U2 code in, compile check green; the two Unity
suites still to run. Contracts open once the story has taught what they use, not after the ending;
the finale's unmapped slot moves to fifth.

**Related:** [plans board](../README.md) · [track](freelance-track.md) ·
[freelance board](../../solutions/flow/freelance-board.md) · [ending hook](../../solutions/narrative/story-arc.md) ·
[launch](freelance-launch.md) · [first update](freelance-update.md) ·
[dark systems](../../solutions/bake/dark-systems.md)

## Goal

After the ending, the launch ten play like the start of the game again: `90_01`–`90_05` are the
singles chapter 1 teaches. Open each contract as soon as the story has taught what it uses, so the
board is side work between chapters, not an anticlimax after the ending.

## Decisions

- **Gate by chapter, one trait at a time.** For each trait a contract uses, find the story's first job
  with that trait. The contract opens once the latest of those jobs' chapters is passed
  (`LevelSelector.IsChapterPassed`). The traits:
  - **Ships:** at least the contract's count (`ships.Length`, empty is one).
  - **Anchor** (a `fixedMass` source) and **repulsor** (a `pushes` source): chapter 3's bodies.
  - **Sunless** (no `centreOnly` source): the sold star.

  Traits are checked apart (changed 2026-12-01). A contract never depends on one story job that
  carries a whole mix, so a rebake of one job can delay a contract but never shut it. All of it is read
  from the baked `PuzzleData`; there is no new authored field. A trait the story never shows keeps the
  contract shut. The launch ten need only ships: singles open after chapter 1, two-ship fleets after
  chapter 2.
- **The update needs the traits, not new code.** In the [first update](freelance-update.md), the
  three-ship fleets `90_15`–`90_20` wait for the first three-ship story job, and the body contracts
  `90_11` (repulsor) and `90_12` (anchor) wait for chapter 3. By ships alone those two would open
  after chapter 1.
- **No sold star before the story's.** The dark contracts `90_13` and `90_17` open only after the
  chapter of a dark story job (02_05 once [dark systems](../../solutions/bake/dark-systems.md) U1 ships). A player then
  meets the sold star in the story first, as that plan wants. With a dark 02_05, both open after
  chapter 2. If 02_05 stays lit and 03_02 is dark, both open after chapter 3. If neither goes dark,
  both stay shut.
- **Open is per job, not a prefix.** `RunProgress` takes an optional opened mask; the story keeps its
  prefix, the board adds its open jobs. Locked contracts show as locked nodes on the board's system.
- **The board appears with its first open contract.** No open contract, no fourth system (as before
  the ending today).
- **The story keeps the pulse.** While the story is unfinished, the map's focus is the story's
  current job; board jobs breathe but do not pulse. After the ending the focus is the board's first
  open unsolved job, as today.
- **The board bulletin fires with the first open contract** (once per save, same keys), not after the
  ending. A save that already saw it does not get it again.
- **Coverage, the wire and the ending stay the story's.** Unchanged from the [track](freelance-track.md).
- **The finale's unmapped slot moves to fifth.** The player has seen the board since chapter 1, so
  the ending map is story + board, with the unmapped system after the board. The ending's star total
  stays the story's.
- **The unmapped system stays after the ending.** Every map after the ending reserves the slot and
  shows the dim system and its ring, so the ending hands back with no jump and the hook stays until
  1.2. Its share is the board's job count, as in the finale.

## Units

### U1 — the gate, the composed map and the bulletin

- `PuzzleData` reads its ship count and traits; a `BoardGate` in `Persistence` returns the opened
  mask for the post-story jobs from the story levels and the level cookies.
- `RunProgress` opened mask; `MapRunCookies.BuildMap` composes when any contract is open, story focus
  while the story is unfinished; `IsBoardBulletinDue` uses the gate.
- Tests (Persistence, fast): a single opens after chapter 1 and not before; a fleet waits for the
  fleet chapter; an anchor single waits for the anchor chapter; a sunless contract waits for the first
  sunless story job and stays shut without one; the story pulse holds before the ending; the bulletin is due with the first open
  contract; the post-ending tests stay green.
- Exit: the fast and Persistence suites are green.

### U2 — the ending and the unmapped slot

- `MapRun` carries the future share; `RunMap.Build(MapRun)`; `RunEndingState` builds the composed map
  with the future slot; `RunEndingView` shows the story's star total.
- `PuzzleSelectionState` shows the dim system and its ring when the map has a future slot, and hides
  them on `Exit`; wire `futureView` and `mapOutlines` in `Game.unity`.
- Tests: the ending map's systems equal the next map's; the ending total ignores board stars.
- Exit: the fast suites are green.

## Implementation review (2026-12-01)

U1 and U2 are in code, and `Game.unity` wires the new `PuzzleSelectionState` fields. Nothing blocks the
headset pass. 2026-12-02: the fast suites (SpaceShaping, PuzzleSelection, Persistence) pass, 210/210;
the bake-heavy Creator suite still runs in the bake checkout once its current job ends.

### Follow-ups

- **The unmapped slot's size follows the board.** `MapRunCookies.BuildMap` passes `board.Count` as
  the future share. When the update grows chapter `90` from ten to twenty, a save past the ending lays
  the arc out again and the unmapped system doubles. Fix: a fixed share (for example, a story
  chapter's size) shared by `BuildMap` and `RunEndingState`. **Fixed 2026-12-01:** the share is the
  story's jobs over its chapters (21 / 3 = 7), set in `MapRunCookies.UnmappedShare`; the ending and
  the selection both read it through `BuildMap`.
- **No open contract drops the unmapped slot.** `BuildMap` returns the story-only map before reading
  `ended` when `BoardGate.AnyOpen` is false, so a save past the ending with no covered contract loses
  the future slot too. The launch ten are all open after the ending, so this cannot happen today.
  Fix: reserve the slot whenever the ending is seen. **Fixed 2026-12-01:** the story-only map also
  carries the slot once the ending is seen.
- **The ending's pulse moves to the board.** After `MarkEndingSeen` the composed map's focus is
  `BoardFocus`, so while the ending plays the pulse sits on the board's first open contract, not on
  the story's last job. It matches the next map, so there is no jump. Decide on the headset whether it
  reads as a hint toward the board or as a distraction. (Decision, not a fix.)
- **Stale layout test.** `MapChapterTests.BuildEnding_MatchesTheNextMapsSystems` still checks the old
  premise (the future slot sits where the board appears next). `MapRunTests.BuildMapRun_MatchesTheNextMapsSystems`
  now covers the real contract. Delete the old test, or rename both `BuildEnding_*` tests to
  `BuildMapRun_*`, since `RunMap.BuildEnding` is gone. **Fixed 2026-12-02:** the old test is deleted;
  `BuildEnding_AddsNoJobsOrStars` is now `BuildMapRun_AddsNoJobsOrStars`.
- **`MapRunTests` is 295 lines,** over the 250-line type limit. Move the bulletin and pulse tests
  into their own fixture. **Fixed 2026-12-01:** the ending and unmapped-slot tests moved to
  `MapRunEndingTests` (with three new ones for the share), and `MapRunTests` is now under the limit.

Verified fine:
- **Gate:** `BoardGate` checks ships, anchor, repulsor and sunless, each against its own first story
  job (per trait since 2026-12-01).
  `PuzzleData.HasBody` skips the sun source.
- **Composed map:** `RunProgress.FromOpened` keeps the story prefix and per-job board flags.
  `CombineOpened` keeps the story's current job open. `StoryFocus` mirrors `HighestCurrentIndex` on
  the story.
- **Selection and bulletin:** `IsBoardBulletinDue` needs an open contract and no seen cookie. Coverage
  and the sector read story progress. `PuzzleSelectionState` shows the future slot on `ShowMap` and
  hides it on `Exit`.
- **Ending:** `RunEndingView` shows the story's star total from a story-only map. The ending's
  `Finish` hides the future slot before the selection shows it again.
- **Rules and tests:** every type is under 250 lines, apart from the test file above. `BoardGateTests`
  covers every trait.

## Manual check (headset)

1. Fresh save: no board until 01_07 is solved; then the console types the two board lines and the
   board appears with `90_01`–`90_05` open and `90_06`–`90_10` locked.
2. The pulse stays on 02_01, not on a contract.
3. Solve a contract mid-run: stars show on the board, coverage and the wire do not count it.
4. Solve chapter 2's last job: `90_06`–`90_10` open; no second bulletin.
5. The ending plays once at 03_06, with the board on the map and the story's star total.
6. The unmapped system fades in fifth, after the board, and stays on the map after the ending with
   no jump.
7. Five systems on the arc stay in seated reach and do not read as clutter mid-run (tuning: hide the
   locked contracts until they open if they do).
8. Restart the app: the board and its open contracts are still there; no bulletin.
9. With the update: a save mid-chapter 2 sees `90_11`–`90_20` locked. A save past the ending sees
   them open, with the pulse on `90_11`.
