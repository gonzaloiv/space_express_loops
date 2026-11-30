# Chapter 3

**Status:** now · space shaping · updated 2026-11-30 — chapter 3's ~6 jobs on broken bodies, its
episode, lines and the release's ending. The mechanics are [anchors](chapter-3-anchors.md),
[pinch refusal](chapter-3-pinch-refusal.md), [repulsors](chapter-3-repulsors.md) and
[fleet bodies](chapter-3-fleet-bodies.md).

**Bakes:** off the editor — U2 (the jobs) ([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor), `docs/tools/bake.ps1`).

**Related:** [plans board](../README.md) · [release](../../design/release.md) ·
[chapters](../../design/chapters.md#chapter-3--broken-bodies-store-release) ·
[lore](../../design/world/lore.md#episodes)

## Goal

A playable chapter 3 that uses anchored planets and repulsors and closes the story: ~6 jobs, the
episode opener, Jim's lines and the ending.

## Depends on

- U1 needs nothing. U2's single-ship jobs need [anchors](chapter-3-anchors.md),
  [pinch refusal](chapter-3-pinch-refusal.md) and [repulsors](chapter-3-repulsors.md) (or anchors
  only if the 1 Dec gate fails); the capstone needs [fleet bodies](chapter-3-fleet-bodies.md) at one
  zone (per `jobs.md`), and its body-fleet seed is still open. If fleet bodies slips, bake 3-1…3-5
  first and the capstone last. Fleet bodies' 2026-11-30 findings (cube range after body marking, the
  scalable-planet guard) are fixed in code; a seed whose anchor fleet bakes, and its `Any` tie
  fixture, are still open. The repulsor validator bug only matters if a job ends up with two
  repulsors, which chapter 3's rows do not.
- [Map arc](chapter-3-map-arc.md): the third system must stay in seated reach.
- [Pinch refusal](chapter-3-pinch-refusal.md)'s start-frame rule: a movable job's
  frame must cover a scalable body, and an anchor is not one. `PuzzleStartFrame.Place` falls back to
  the preferred spot when no candidate accepts, and the validator then fails the frame, so an anchored
  seed with no scalable body near the start is rejected; the scan catches it.
- The [story arc](../../solutions/narrative/story-arc.md): what breaks, the episode and its clients, the
  ≤ 90-character manual rule, the card numbered by play order.

## Units

### U1 — the chapter

- `Chapters/03.asset` and its folder, and a `03` entry in `LevelSelector.asset`'s chapters (the
  selector is the only reader that discovers a chapter; the map's third system follows from the
  `03_xx` levels listed in the chapter, not from the chapter entry). `unlocksAsGroup` off, like
  chapter 2. The title and release keys derive from the chapter id
  (`chapter_03_title`, `chapter_03_manual_release`) — author them as localization values only
  (*EPISODE 3 · THE DAMAGE* / *DAMAGE CONTROL*); the client and cargo rows come from
  [chapters](../../design/chapters.md) §Chapter 3.
- Exit: `03.asset` loads and sits after chapter 2 in the selector, and a selector-order check asserts
  it (`FleetJobsTests` checks only chapter 2 today). The third map system appears once U2 lists the
  first `03_xx` puzzle in `03.asset`'s `levels`: `RunMap.Build` groups the levels it reads through the
  selector, so the chapter entry alone adds no system.

### U2 — the jobs

- Ramp: an anchor on the line → an anchor among decoys → a repulsor to shrink → a repulsor to grow → a
  repulsor and an anchor → a capstone (both, with a fleet). If the 1 Dec gate failed: 3-1 and 3-2 as
  written; 3-3 and 3-4 become anchor jobs; 3-5 and 3-6 use more anchors per job
  ([chapters](../../design/chapters.md) §Chapter 3). The gate is more than seed 38's bake: the
  repulsor's bump must draw before the first pinch in the Play-mode preview and read as a shrink/grow
  on the headset ([repulsors](chapter-3-repulsors.md) §Gate).
- **Contracts.** Add all six to `PuzzleJobContracts.All` as `Pending = true`, then clear it once each
  is baked and wired. Each pins the knobs the bake and validator read: `Anchors` and `Pushes`
  ([anchors](chapter-3-anchors.md), [repulsors](chapter-3-repulsors.md)), `PlanetCount`, `FieldShape`, `Mechanism`, `Zones`,
  `Ships`, `Relation`, `Translatable`, `MinRoutes`, `MinBlockers`, `HasSun`, `SunPlacement`,
  `SunOnChord`, `SunRule`, the `No*` flags and the scramble bounds (`MaxScaleDelta`, `MinScaleDelta`,
  `MinStartDistance`, which encode the design table's low/medium/high column). The six rows are in
  [jobs](../../design/jobs.md#the-run--the-mechanics); tune planets and the scramble bounds, and keep
  the pinned one-zone shape and role. **`MinRoutes = 0` is not neutral:** on a translatable
  single-zone job `PuzzleBrief.ResolveMinRoutes` resolves it to 2, so pin `MinRoutes = 1` (chapter 2's
  movable jobs do); raise a job to 2 only if it is meant to teach routes. A repulsor contract whose
  `Mechanism` is not `Any` must have an answer that changes the pushed body
  ([repulsors](chapter-3-repulsors.md)), so a seed whose cheapest route is a normal planet is
  rejected; the capstone's `Any` is exempt. A fleet cannot request `Mixed`
  (`PuzzleBrief.SupportsFleetRole`), so the capstone asks `Any` — and with `Any` no shipped check
  proves the repulsor is used, so the fleet bodies tie fixture must cover it; that fixture is still
  missing (its 2026-11-29 review), so add it before clearing 3-6.
- **Scan, pin, then bake.** Fix the ids to play order (`03_01`…`03_06`) before the first bake;
  chapter 2's renumbering later touched ids, assets, contracts, lines and the chapter
  ([lessons](../../lessons.md)). `-Mode bake` bakes from the contract's `Seed`, not from a `-Mode scan`
  (`PuzzleBatchBake`, `PuzzleTestSetBuilder.FindJob`); for a fleet, an `Attempts` window above one
  scans forward from that seed and stops on the first pass. Scan the seeds, pin a passing one with `Attempts = 1`
  (a window above one can bake `Seed + attempt`, not the seed you pinned), then bake. A bake writes
  `Chapters/03/Job_03_xx_Puzzle.asset` and its answer only.
- **The chapter order is hand-wired.** No tool appends to a chapter's `levels`
  (`PuzzleJobChapterTests`: "Bakes no longer rewrite `Chapters/<nn>.asset`"). List the six puzzles in
  `03.asset`'s `levels` in ramp order yourself;
  `PuzzleJobChapterTests.EnabledContracts_AreListedInTheirChapter` fails until you do.
- **Sun placement is pinned in the contract, before the scan** (decided 2026-11-27): neither the
  centred look nor the edge is fixed for the chapter, but the bake reads the contract — the scanner
  takes the brief and `CreateSeed` copies the fields — so a seed cannot choose them. Pin
  `HasSun = true`, `SunPlacement`, `SunOnChord` and `SunRule`; if a seed then fails `NoSunAnswer` or
  the role, change the contract or scan another seed. A centred sun cannot meet `NoSunAnswer` in a
  fleet, so pin `OffCorridor` on the capstone like chapter 2.
- **3-5 and 3-6 ship at one zone (decided 2026-11-30).** A `Mixed` two-zone repulsor job is rejected
  (`PushesNeedOneZone`) and a two-zone fleet is unsupported (`PuzzleMultiShipSearch.Prepare`), so 3-5
  is `Clear` with one anchor and one repulsor, and 3-6 is `Any` with three fan-out ships at one zone.
  [Jobs](../../design/jobs.md) rows 3-5/3-6 and 3-5's manual line ("one Wrap") follow.
- **Unproven shapes (scan these first).** 3-1 and 3-2 are anchored `Curve` jobs, but the only
  anchored bake test (`Bake_AnchoredField_MarksTheChord`, seed 2) uses the fixture's default
  mechanism, not `Curve`: scan for an anchored `Curve` seed before writing the other contracts. 3-4's
  `Curve` repulsor is likewise unproven (no curved seed in 1–24 as of 2026-11-29): pin a curved seed
  or use the anchor fallback. 3-3's `Clear` repulsor is proven (seed 38).
- **The capstone's blocker is the seed, not the marking.** Fleet bodies now marks anchors and
  repulsors on the chosen ships (`PuzzleMultiShipBake.ConfirmZone`), but no fleet seed bakes with an
  anchor yet (seed 13 ends `NoSolution`), and a repulsor-only fleet is unproven. Until
  [fleet bodies](chapter-3-fleet-bodies.md) proves one, the capstone options are a crafted body field
  or a body-aware anchor choice; a repulsor-only fleet would drop the anchor and needs the 3-6 design
  changed first. Do not clear its `Pending` before a body fleet bakes.
- **Test cost.** `ShippedJobs_MeetTheContract` is not `[Explicit]`, but it replays each enabled job's
  stored answer and does not search (`PuzzleAnswerReplay`), so chapter 3 adds no bake time there. It
  does fail until every enabled contract has its asset and answer, which is what `Pending = true`
  holds back. The search test, `JobSet_MeetsTheContract`, is already `[Explicit]`, and
  `PuzzleJobChecks` names both. Do not move `ShippedJobs` behind `[Explicit]`: it is the only check
  that a shipped answer still lands, and replay is cheap.
- Exit: the job assets validate, sit in `Chapters/03` and are listed in `03.asset` in play order
  (extend the play-order check, which covers chapter 2 only, to chapter 3).

### U3 — lines, manual and the ending

- Jim's opener: entries `chapter_03_init_01…`, played through the fragment `chapter_03_init` (not
  `_init_01`; `PuzzleStartState` gates on `HasLines`), per-job lines, the chapter bulletins
  (`chapter_03_bulletin_01..03`), and the manual
  entries from [jobs](../../design/jobs.md#chapter-3--broken-bodies) §Chapter 3 (one rule plus one
  fine-print line, ≤ 90 characters each; the final entry carries the "eleven years" note). That table
  is the source of truth — edit it first, then the sheet.
- **The ending moves by itself.** `RunEndingState` fires on `RunProgress.IsComplete` and re-arms on
  `progress.Count`, so it plays after chapter 3 once the chapter exists. The work is the content:
  `RunEndingView`'s `jimKeys` (`run_ending_jim_01..03` fragments, whose clips are
  `run_ending_jim_01_laughing`, `run_ending_jim_02`, `run_ending_jim_03_win`) and `consoleKey`
  (`run_ending_console`, typed on screen — put the roadmap slogan *"Today the space. Tomorrow the
  time."* at its end). Regenerate all three mp3s after the rewrite; a key-stable text edit leaves the
  old clip.
- **The exit cue and the lit-map cue** start almost together: keep the lit-map cue and drop the exit
  cue on the run's last job. The exit cue plays in `PuzzleCompleteState.ReturnToSelection`; the
  selection state put the solved puzzle in the client (`PuzzleSelectionState.EnterJob`), so read it
  there with `memoryDataClient.Get<PuzzleData>()` (no field is needed) and skip the cue when
  `levelSelector.IsLast(puzzle)` and the ending will play
  (`!RunProgressCookies.HasSeenEnding(playerData, progress.Count)`), so a replay of the last job is
  not silent. Decide on the headset if the order reads wrong.
- `SectorWire.LineCount` is already 22 and `sector_wire_16..21` are already authored as chapter 3's
  six lines (02_08 parked shifted the tail down from 23); confirm the values and the seams, but do not
  re-key them. Drop `SectorWireTests.PlannedChapterThreeJobs` when U2 lists all six levels in
  `03.asset`, not when the empty asset lands — otherwise `LineCount_IsTheBootLinePlusEveryChapterJob`
  expects 16 against 22 — and read `ChapterJobs("03")`.
- Write the sheet values, then pull: the chapter title and manual release, the six `_client` and
  `_cargo` rows (`PuzzleData.ClientKey`/`CargoKey`), the manual entries, the opener and bulletins, the
  ending, and the six wire lines. List every spoken key (opener, per-job, ending) and generate its
  clip; a key-stable text edit later needs the clip regenerated by hand.
- Exit: the chapter plays end to end, ending included. Freelance is [its own
  plan](../backlog/freelance-jobs.md); the
  chapter does not gate on it.

## Manual check (headset)

1. Chapter 3 opens after chapter 2's last job, with its episode opener and the third map system.
2. The anchor jobs are solved through the neighbours, not the anchor.
3. The repulsor jobs read before the first launch.
4. The ending plays after chapter 3, not after chapter 2; only the lit-map cue plays at the end.
5. Every new spoken line plays its clip.
6. Replaying the last job after the ending returns to the map with its exit cue, not silently.
7. The capstone's three ships all land on the shipped answer.
8. The six chapter 3 wire lines type in order as the jobs solve.
9. Time each job; the target is ~3 min.
