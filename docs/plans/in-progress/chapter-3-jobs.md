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
[jobs](../../design/jobs.md) §Chapter 3.
- Exit: `03.asset` loads and sits after chapter 2 in the selector, and a selector-order check asserts
  it (`FleetJobsTests` now checks chapters 2 and 3). The third map system appears once U2 lists the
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
- **Scan results (2026-11-30; 200 seeds each, 03_06 20).** Reports are in
  `../our_space_bake/Logs/bake-03_0x.txt`; the first pass ran at `67e4ec59`, the 03_03/03_04 rescans
  at `313d5392`.

  | Job | Passing | Pick (window · scale delta · start) | State |
  |---|---|---|---|
  | 03_01 anchor, `Curve` | 6 | **127** (0.33 · 0.41 · 0.42) | baked |
  | 03_02 anchor among decoys, `Curve` | 23 | **26** (0.27 · 0.49 · 0.57); 109 next | baked; 190 skipped (scale 0.14 reads as no edit) |
  | 03_03 repulsor to shrink, `Clear` | 0 `Spiral` 10; 1 `Spiral` 12 (79, no-edit); **3 `Cluster` 12** | **200** (0.15 · 0.245 · 0.29) | baked |
  | 03_04 repulsor to grow, `Curve` | 1 `Spiral` 12 (17, fragile); **1 `Cluster` 12** | **127** (0.060 · 0.219 · 0.291) | baked; 17 not shipped |
  | 03_05 anchor + repulsor, `Clear` | 4 | **18** (0.17 · 0.21 · 0.28); 200 next | baked |
  | 03_06 capstone fleet, `Clear` | 1/20 | **9** (0.196 · 0.40 · 0.364) | baked; body-aware anchor choice |

  Anchors bake; repulsors are field-sensitive. 3-3's 10-planet `Spiral` failed on `NoPushCandidate`
  (87) and `NoSolution` (104); both repulsor rescans then landed on the 12-planet `Cluster` field
  (3-3 seed 200, 3-4 seed 127). Gate seed 38 was baked with the test fixture's default settings, not
  the project's, so it did not carry over.
  - **3-3:** `Cluster` 12 passed 3; seed 200 is the widest with a real move (0.29) and a 0.245 scale
    delta.
  - **3-4:** `Cluster` 12 passed 1; seed 127 moves 0.29 from the answer with a 0.219 scale delta and
    a 0.060 window, better than seed 17's 0.151 start and 0.055 window.
  - **1 Dec repulsor gate:** all three repulsor jobs are now `Cluster` 12. Check on the headset that
    they read as different fields (3-3 shrinks, 3-4 grows, 3-5 shrinks with the anchor); the
    `jobs.md` rows 3-3/3-4 now say `Cluster` 12.
  - **Baked and integrated 2026-11-30:** 03_01..03_06, answers in `Answers/03_0x.asset`; listed in
    `Chapters/03.asset` and enabled. 03_06 seed 9 (1/20) is the body-aware anchor choice's pass.
- **The capstone is baked (2026-11-30).** The body-aware anchor choice in `PuzzleMultiShipSearch`
  tries each eligible anchor and keeps the set whose runs still rescue; the full 3-ship anchor +
  repulsor capstone passed at seed 9 (1/20, window 0.196, scale 0.40, start 0.364). Fleet bodies'
  seed blocker and its `Any` tie fixture are closed.
- **The capstone path (decided 2026-11-30): scan simpler shapes first, code last.** **Done — option
  2, not the variants:** the body-aware anchor choice passed on the full contract; 3-6 keeps 3 ships,
  one anchor and one repulsor. The variants stay as the fallback history. Three options, in this order:
  1. **Simplify 3-6 (no code, scans only; about an hour in the bake checkout, alongside the headset
     test of the five).** Edit the 3-6 contract and scan 200 seeds per variant, in this order; stop at
     the first that passes:

     | Variant | Contract change | Why it may bake | Scan |
     |---|---|---|---|
     | A | 3 ships, `Anchors = 0`, `Pushes = 1` | the anchor is what breaks fleets (it sits on a chord); a repulsor sits beside the runs | ~15–30 min on all cores |
     | B | `Ships = 2`, `Anchors = 1`, `Pushes = 1` | fewer chords for the anchor to break, ~3× cheaper per seed | ~5–10 min |
     | C | `Ships = 2`, `Anchors = 0`, `Pushes = 1` | the safest fleet shape with a body | ~5 min |
     | D | single ship, anchor + repulsor, 14 planets | proven shape (3-5 baked it); repeats 3-5, so the weakest capstone | minutes |

     A and C drop the anchor from the finale (it already has 3-1, 3-2 and 3-5); B and C break chapter
     2's three-ship finale. When one passes: pin it, bake, and update the 3-6 row in
     [jobs](../../design/jobs.md) (ships, bodies) and the capstone line in Jim's lines if it names
     three ships (`level_03_06_init_02`, "Three ships, one origin"). Record each variant's
     passing count and the body-fleet timing (below) here.
  2. **Make the full capstone bake (code, time-boxed to about half a day)**, only if no variant passes:
     a crafted body field, or a body-aware anchor choice that keeps the chosen ships rescuable
     ([fleet bodies](chapter-3-fleet-bodies.md) owns it).
  3. **Ship chapter 3 at five jobs**, last resort: 3-5 is the finale and the run is 20 story jobs.
     Costs `SectorWire.LineCount` (21), one wire line, the "21 story jobs" mentions, and moving the
     "eleven years" manual entry and the audit-office client to 3-5.
- **Test cost.** `ShippedJobs_MeetTheContract` is not `[Explicit]`, but it replays each enabled job's
  stored answer and does not search (`PuzzleAnswerReplay`), so chapter 3 adds no bake time there. It
  does fail until every enabled contract has its asset and answer, which is what `Pending = true`
  holds back. The search test, `JobSet_MeetsTheContract`, is already `[Explicit]`, and
  `PuzzleJobChecks` names both. Do not move `ShippedJobs` behind `[Explicit]`: it is the only check
  that a shipped answer still lands, and replay is cheap.
- Exit: the job assets validate, sit in `Chapters/03` and are listed in `03.asset` in play order
  (extend the play-order check, which covers chapter 2 only, to chapter 3).

### U3 — lines, manual and the ending

**First draft in (2026-11-30):** `Levels_en` holds the chapter title and release, the opener
(`chapter_03_init_01..04`), the three bulletins, every job's client, cargo, manual entry and Jim lines
(`level_03_0x_*`), and the rewritten ending (the slogan closes `run_ending_console`). `Global_en`
reorders `sector_wire_17..19` so the anchor line follows the anchor jobs and the repulsor line follows
3-4. A stray blank line in `Global Shared Data.asset` had hidden `sector_wire_15..21` from Unity, and
it is removed. Left: read the draft and edit it, mirror it to the sheet, add the 39 spoken keys to
`TableDownloader.keys` and generate their clips (including the three ending clips, whose text
changed).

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
  re-key them. Done 2026-11-30: `SectorWireTests` reads `ChapterJobs("03")` (six levels) and the
  planned constant is gone; `LineCount_IsTheBootLinePlusEveryChapterJob` passes.
- Write the sheet values, then pull: the chapter title and manual release, the six `_client` and
  `_cargo` rows (`PuzzleData.ClientKey`/`CargoKey`), the manual entries, the opener and bulletins, the
  ending, and the six wire lines. List every spoken key (opener, per-job, ending) and generate its
  clip; a key-stable text edit later needs the clip regenerated by hand.
- Exit: the chapter plays end to end, ending included. Freelance is [its own
  plan](../backlog/freelance-jobs.md); the
  chapter does not gate on it.

## Tail — body-fleet scan cost

Moved from the closed bake tooling plan
([scan timings](../../solutions/bake/seed-scan-timings.md)). The 15-minute / 132 s a seed figures are
the pristine fleet pass; 3-6 has a body brief (anchors and pushes) and runs a second probe on the
body-marked field. The contract exists (`Pending`, seed 9, 14 planets) and is baked. The 20-seed body scan reads
`wallMs=212852` (3.55 min), `wallPerSeedMs=10642`, `cpuMs=3013443` (~150.7 s/seed), `probeMs=2990150`,
`sims=363924` and `passing=1`; a 200-seed capstone scan is ~16 min at 31 workers. Put the number in
AGENTS and [seed scan timings](../../solutions/bake/seed-scan-timings.md), and size the capstone scan
from it; the caveat is already in both.

## Testable build — all six, integrated

All six are baked, listed in `03.asset`, enabled, and green: `FleetJobsTests` 6/6 (chapter-3 play
order and selector), `SectorWireTests` 5/5, `PuzzleJobChapterTests` 2/2, and
`ShippedJobs_MeetTheContract` 1/1 (03_06 included). The five-job staging is history.

1. **Build to the headset and read it.** The run now ends after 03_06: the 1 Dec repulsor gate (the
   bump draws before the first pinch; shrink and grow read), 03_04's narrow window (0.060), the three
   `Cluster` 12 jobs read as different fields, the capstone's three ships and its repulsor, and Jim's
   chapter-3 text with the missing clips falling back to text.
2. **Audio is not needed for the test.** `LocalizedTTSVoice` shows the text for its reading time when
   a clip is missing; the ending clips are stale but the test reads text. Dark-systems rebakes are not
   needed either.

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
10. The three repulsor jobs read as different fields: 3-3 shrinks, 3-4 grows, 3-5 shrinks with the anchor.
