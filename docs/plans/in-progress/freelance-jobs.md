# Freelance — the jobs

**Status:** now · space shaping · updated 2026-11-30 — U1–U2 done: twenty rows, the empty `90`
chapter, the graded-job exit and the launch card keys. The remaining work moved to
[freelance launch](freelance-launch.md) and [freelance update](../backlog/freelance-update.md).

**Related:** [plans board](../README.md) · [track](freelance-track.md) · [release](../../design/release.md) ·
[chapters](../../design/chapters.md#freelance-contracts-store-release)

## Goal

Ten contracts on the post-story system at launch, the other ten in the first update: 1–3 stars, one
client and cargo line, no Jim. The story's epilogue, in two batches.

## Decisions

- **Launch scope, decided now.** Ten contracts (slots `90_01`–`90_10`, the easy half) ship at launch;
  slots `90_11`–`90_20` (the hard half) ship in the first update. This is the fallback taken now, not a
  risk left in the plan. The update appends the ten to the same chapter, so no code changes.
- **Its own chapter id: `90`, not `04`.** Saves, cookies and the card key off the job id
  (`PuzzleJobContracts.ChapterOf`, `LevelData.GetChapterId`); the manual version parses that id as an
  int (`PuzzleData.cs:55-59`), so `90` is safe. `04_xx` would collide with a later story chapter 4
  ([later chapters](../../ideas/later-chapters.md)) in players' saves.
- **Sun placement:** single-ship contracts keep the centred sun with `NoSunAnswer`; fleet contracts use
  `OffCorridor` ([chapters](../../design/chapters.md)), since a centred sun cannot meet
  `NoSunAnswer` in a fleet. **Exception:** `90_03` (the launch Clear single), `90_05` (the two-zone
  single, reseeded 2026-12-01 to an edge sun: `OutOfZone`, seed 104) and `90_02` (the two-route
  single, mirroring 01_06) use `OutOfZone` per the
  [launch plan](freelance-launch.md) (2026-11-30; `90_05` 2026-12-01).
- **No dark slots at launch** (changed 2026-11-30). The launch ten are all lit: nothing in the story
  introduces a sunless system before the update, so a dark contract would be the player's first one,
  with no Jim and no manual to frame it. The two dark slots move to the
  [first update](../backlog/freelance-update.md) (`90_13` fleet, `90_17` single), shipped with the
  story's dark jobs ([dark systems](../backlog/dark-systems.md)). `90_04` and `90_09` become lit.
- **The bakes do not wait for the track.** The rows, the empty `Chapters/90.asset` and the scans need
  no map code: commit U1, merge it into the bake checkout and start U3's scans; the
  [track](freelance-track.md) is built alongside. Wiring the chapter into `postStoryChapters` and
  playing a slot on the headset do wait for the track's selector (U1b, U3). One checkout is enough: a
  fleet scan runs on every core (`bake.ps1 -Workers`, default
  cores − 1). A fleet seed takes ~43 s of CPU with two ships and ~2.2 min with three; 200
  three-ship seeds take ~15 min on 31 workers ([scan speed](../../solutions/bake/seed-scan-timings.md)).
- **It lives on the post-story track** ([track](freelance-track.md)): hidden until the ending is seen,
  then fully open. Coverage, the wire and the ending stay the story's.
- **Order is the chapter asset, not the ids.** Slots are baked in order anyway, so `90_01`…`90_10` read
  in play order; the card shows `JOB 90-01` (`JobCardPanel.cs:98`).
- **Taught mechanics only:** Curve, Clear, single-ship two-zone, 2–3 ship fleets; broken bodies only if
  chapter 3 ships them. No multi-zone fleets (dropped, `release.md:49-53`).
- **No Jim, no manual, no clips.** No `chapter_90_init` (opener skipped, `PuzzleStartState.cs:59-64`);
  every contract sets `noIntro`, which hides the edition card (`PuzzleEditionState.cs:100-104`). The
  manual is hidden only because U2 authors no `..._manual_entry` key: `MapSelectionReadout` passes
  `includeManual` for every open job and the card renders any key it finds
  (`MapSelectionReadout.cs:18-32`, `JobCardPanel.cs:95-104`). No complete/fail keys:
  `PuzzleCompleteState` skips a cue with no entries and returns (`PuzzleCompleteState.cs:91-99`,
  `TtsPresenter.cs:104-115`).
- **A graded job keeps its exit.** `noIntro` also hides the Exit gesture (`PuzzleEditionState.cs:94-95`),
  so show Exit on first entry as today, and on every entry of a graded `noIntro` job (a failed
  freelance contract still offers it); job 1 keeps no exit (U1).
- **A bake writes the job, not the chapter.** A bake saves `Chapters/90/Job_90_xx_Puzzle.asset` and
  its answer at `PuzzleCreator/Answers/90_xx.asset`; it never touches `Chapters/90.asset`, whose
  order is set by hand. The human edit that lists a slot rides the same commit as its unpin (U3
  step 4), so `PuzzleJobChapterTests` never sees an enabled slot missing from the chapter.
- **`Pending` until baked, flipped with the listing.** Every slot starts `Pending`, so the shipped
  check and the chapter check skip it; `Pending` does not matter to the bake. Each slot takes the
  three commits in [AGENTS](../../../AGENTS.md#bakes-run-off-the-editor) (U3): the pin on
  `our-space`, the asset and answer on `bake`, then the unpin and the chapter listing on `our-space`.
  The contract file is only ever edited on `our-space`, and a bake branch never commits the chapter
  asset.
- **Every slot uses the search.** One path: scan the slot's seeds, pin a passing seed, bake. There is
  no generator to choose between.

## Units

### U1 — the rows, the empty chapter and the exit

- Twenty `PuzzleJobContract` rows `90_01`…`90_20` in a sibling `PuzzleFreelanceContracts` file, joined
  into `PuzzleJobContracts.All`. The `PuzzleChapterThreeContracts` pattern keeps each type under the
  250-line limit. Every row starts `Pending` with `Seed = 0` until pinned; each row states its
  mechanic, ships, zones, planet count, `FieldShape`, `StartRule`, `MinRoutes`, `MinBlockers`,
  relation, `Translatable` and `NoFail`. The launch half sets `MaxScaleDelta`; the update half sets
  `MinScaleDelta` and `MinStartDistance`; `GrowOnly` stays the default false. `NoIntro` is set on
  every row, and `NoGrade` stays false for the 1–3 stars.
- `Chapters/90.asset` and its `.meta`, empty (`levels` an empty array), plus `chapter_90_title` for the
  map (wording with U2). Not wired yet: an empty chapter must not appear as a fourth system (U1b).
- `PuzzleEditionState.ShowPrompts`: show `GestureKind.Exit` when
  `(!puzzle.noIntro && !restart) || (puzzle.noIntro && !puzzle.noGrade)`, so a graded freelance
  contract can be left on first entry and after a restart, while job 1 keeps no exit.
- Exit: the rows compile, a small contract-table test asserts the twenty ids are unique
  (`90_01`…`90_20`), and the fast and Creator suites stay green with all twenty pending. (Hidden
  before the ending, 0/10 after it, is checked once the [track](freelance-track.md) lands.)

### U2 — lines

- Ten client and cargo pairs for the launch slots (the other ten with U5), in the release's voice; the
  map title. Author no `level_90_xx_init_01…`, no `level_90_xx_init_manual_entry`, no
  `level_90_xx_complete` / `_fail`, no `chapter_90_init` and no `chapter_90_bulletin`.
- Exit: every launch card reads `JOB 90-xx`, client and cargo, with no manual rule; the keys exist
  before the bakes.

### Moved out (2026-11-30)

- The selector wiring (old U1b), the launch bakes (U3) and the headset pass (U4) are now
  [freelance launch](freelance-launch.md).
- The first update's ten (U5) is [freelance update](../backlog/freelance-update.md).

## Review fixes (2026-11-30)

U1–U2 match the plan (commit `3adc2f61`):

- The twenty rows start `Pending` with `NoIntro`.
- The dark slots were `90_04` (one ship) and `90_09` (a fleet); since 2026-11-30 they are lit and
  the dark pair is `90_13` / `90_17` in the update.
- The Exit rule only changes graded `noIntro` jobs. 01_01 is `noIntro` but `noGrade`, so it keeps
  no Exit.
- `Chapters/90.asset` is empty and not yet in `postStoryChapters` (U1b).

To do:

1. **The bakes can start** ([launch](freelance-launch.md) U2). The rows are committed on `our-space`.
   Merge them into `bake` and scan the fleet slots first.

Applied (2026-11-30): the 21 keys are on the remote Levels sheet, so the next pull preserves them;
`FreelanceRows_AreUnique` dropped; the absent-key assertions added to `PuzzleFreelanceKeyTests`.

## Open

- None. The map title is `THE BOARD · OPEN CONTRACTS` (U2).

