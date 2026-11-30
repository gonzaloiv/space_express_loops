# Freelance — the jobs

**Status:** now · space shaping · updated 2026-11-30 — U1–U2 in: twenty rows, the empty `90` chapter,
the graded-job exit and the launch card keys; U3's bakes next. The map wiring and headset play wait
for the track. Follows the bake overhaul: one checkout on every core, a bake writes its job and
answer, the chapter order is set by hand.

**Bakes:** off the editor — U3 and U5 (a seed scan and a bake per slot, ~2 attempts each)
([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor), `docs/tools/bake.ps1`).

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
  `NoSunAnswer` in a fleet. The two dark slots have no sun.
- **Two dark slots** (decided 2026-11-30): two of the launch ten, one in each half of them and not in
  a row, are sold-star systems (`HasSun = false`, one extra planet, one single-ship and one fleet); the
  story jobs' dark variant is [dark systems](../backlog/dark-systems.md) U1–U2, and these two slots are its U3.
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
  relation, `Translatable`, `NoFail`, `GrowOnly` and the scramble bounds (`MaxScaleDelta`,
  `MinScaleDelta`, `MinStartDistance`); `NoIntro` is set on every row, and `NoGrade` stays false for
  the 1–3 stars.
- `Chapters/90.asset` and its `.meta`, empty (`levels` an empty array), plus `chapter_90_title` for the
  map (wording with U2). Not wired yet: an empty chapter must not appear as a fourth system (U1b).
- `PuzzleEditionState.ShowPrompts`: show `GestureKind.Exit` when
  `(!puzzle.noIntro && !restart) || (puzzle.noIntro && !puzzle.noGrade)`, so a graded freelance
  contract can be left on first entry and after a restart, while job 1 keeps no exit.
- Exit: the rows compile, a small contract-table test asserts the twenty ids are unique
  (`90_01`…`90_20`), and the fast and Creator suites stay green with all twenty pending. (Hidden
  before the ending, 0/10 after it, is checked once the [track](freelance-track.md) lands.)

### U1b — the selector wiring (after the track)

- After the [track](freelance-track.md) adds `postStoryChapters` (its U1) and composes it on the map
  (its U2), add `Chapters/90.asset` to it when the first slot is listed (U3); an empty chapter is
  never composed onto the map.
- Exit: `GetChapter` and `GetLevelOrdinal` resolve the chapter and its ids, and no empty fourth system
  appears after the ending.

### U2 — lines

- Ten client and cargo pairs for the launch slots (the other ten with U5), in the release's voice; the
  map title. Author no `level_90_xx_init_01…`, no `level_90_xx_init_manual_entry`, no
  `level_90_xx_complete` / `_fail`, no `chapter_90_init` and no `chapter_90_bulletin`.
- Exit: every launch card reads `JOB 90-xx`, client and cargo, with no manual rule; the keys exist
  before the bakes.

### U3 — bake and play the ten launch slots (off the editor)

- Per slot:
  1. **Scan:** `bake.ps1 -Job 90_xx -Mode scan -Seeds 200` (the dark-systems rebake budget; 200
     three-ship seeds take ~15 min on 31 workers).
  2. **Pin (on `our-space`):** set the passing `Seed` (`Attempts = 1`, still `Pending`), commit the
     contract and merge it into `bake`.
  3. **Bake (on `bake`):** `bake.ps1 -Job 90_xx -Mode bake`; commit the job asset and its `.meta` and
     the answer and its `.meta`, then merge `bake` back into `our-space`.
  4. **Enable (on `our-space`):** in one commit, clear `Pending` and add the slot to
     `Chapters/90.asset` by hand (play order), so `PuzzleJobChapterTests` never sees an enabled slot
     missing from the chapter.
- Play it on the headset; if it is not fun or fair, change the seed or field and bake the same slot
  again (~2 attempts a slot).
- The bake checkout needs U1's rows and empty chapter committed and merged first (AGENTS bake rule);
  fleet slots are the slow ones, so start their scans first. The headset play and U1b's wiring wait
  for the track's selector.
- Exit: ten contracts that play well, `Chapters/90.asset` in play order on `our-space`,
  `ShippedJobs_MeetTheContract` and `PuzzleJobChapterTests` green there after step 4 (the bake
  checkout's copy still has the slot `Pending` and skips both checks).

### U4 — the launch headset pass

- The manual check below, then the timing pass; the build and upload follow the release plan. Needs
  the [track](freelance-track.md) complete (its U1–U3) and U1b wired.

### U5 — the first update's ten

- Bake and play `90_11`…`90_20` the same way (clear `Pending` and list the slot in the same commit);
  write their ten cards. No code, no layout change: the same system grows to twenty.
- Exit: the update ships twenty contracts total; a save that played the first ten keeps its stars.

## Review fixes (2026-11-30)

U1–U2 match the plan (commit `3adc2f61`):

- The twenty rows start `Pending` with `NoIntro`.
- The dark slots are `90_04` (one ship) and `90_09` (a fleet), one in each half and not in a row.
- The Exit rule only changes graded `noIntro` jobs. 01_01 is `noIntro` but `noGrade`, so it keeps
  no Exit.
- `Chapters/90.asset` is empty and not yet in `postStoryChapters` (U1b).

To do:

1. **Put the 21 U2 keys on the remote line sheet before the next pull.** U2 wrote them straight into
   `Levels Shared Data.asset` and `Levels_en.asset`: `chapter_90_title` and
   `level_90_01`…`level_90_10` `_init_client` / `_init_cargo`. A pull from the sheet drops keys it
   does not have, as it did to chapter 3. That breaks the cards and `PuzzleFreelanceKeyTests`. After
   the pull, check that the keys survived.
2. **Drop `FreelanceRows_AreUnique`.** `FreelanceRows_CoverTheTwentySlots` already asserts the ids
   are `90_01`…`90_20` in order, so they are unique.
3. **U3 can start.** The rows are committed on `our-space`. Merge them into `bake` and scan the fleet
   slots first.

Applied (2026-11-30): `FreelanceRows_AreUnique` dropped; `FreelanceRows_CoverTheTwentySlots` still
covers the ids. The key-sheet push and U3's bakes remain.

## Manual check (headset)

1. Before the ending, no fourth system, no freelance stars, coverage still reads the story's count.
2. Solve the story's last job: the ending plays once, as today.
3. On the next map, the freelance system appears with all ten open and the first contract selected.
4. No Jim line or card on entry; the map card shows `JOB 90-xx`, client and cargo, and no manual rule.
5. Enter a contract and use the Exit gesture: it returns to the map without a star.
6. Solving a contract returns to the map, stamps stars, and the tally survives a restart.
7. A failed contract restarts in place, still offers the Exit gesture, and no clip delays the return.
8. Coverage and the wire stay story-only after a freelance solve.
9. Time five contracts; ~1.5 min each (the design's 15 minutes for ten, `chapters.md:141-142`; the
   ~3 min there is the story jobs).

## Open

- None. The map title is `THE BOARD · OPEN CONTRACTS` (U2).

