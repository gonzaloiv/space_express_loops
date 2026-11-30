# Dark systems

**Status:** next · space shaping · updated 2026-11-30 — sold-star systems (`HasSun = false`) as a
variant in the paid release: two story jobs rebaked dark (02_04, 03_02) and two freelance
contracts. No code; rebakes and one manual line. **Order (2026-11-30): after the chapter 3 headset
test and the freelance jobs.**

**Bakes:** off the editor — U1 and U2 ([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor),
`docs/tools/bake.ps1`).

**Related:** [plans board](../README.md) · [later chapters](../../ideas/later-chapters.md) (the idea) ·
[chapter 3 jobs](../in-progress/chapter-3-jobs.md) · [freelance jobs](../in-progress/freelance-jobs.md)

## Goal

A system whose star was sold: the field without its biggest body. A variant like the edge sun, not a
lesson; it reads as the firm's greed (chapter 2 sells the fleet as green, and Slightly Used Stars Ltd.
deals in stars). Spread through the release so it is a recurring surprise, not one more freelance job.

## Decisions

- **No code.** `HasSun = false` is a contract knob the bake supports: `PuzzleSourceCheck` checks the
  sun both ways, and the fleet tests already bake sunless fields. `FieldPlanetSet` hides the sun and
  keeps the job's anchor at the field centre, where the map places it.
- **Convert, do not add.** Story jobs are converted, not inserted, so the 21-job count, the wire
  (`SectorWire`, keyed to solved counts), the ending and the play-order ids stay as they are.
- **Which jobs.** Not chapter 1: job 2 teaches the star and the act ends lean on it, so the chapter
  sets the norm a dark system breaks. Not 02_01 (Jim names the edge sun) nor 01_02. The fits:
  - **02_04, Slightly Used Stars Ltd.** (two ships, fan-out): the star dealer's own system has no
    star. Its cargo is already "two secondhand fusion cores (slightly dimmed)".
  - **03_02, Two Brothers, One Address** (anchor among decoys): baked lit (seed 26), so going dark is
    a rebake. It scanned well lit (23 of 200).
  - **Two freelance slots** in the launch ten, apart from each other (one early, one late). Their
    rows are contracted dark from the start, so the freelance plan bakes them; nothing is rebaked here.
- **A sunless field has one body less.** Give a dark job one more planet than its lit contract.
- **The line lives on the card.** A spoken line would need a clip; the manual entry's fine print is on
  screen. 02_04: *"One origin, two promises: bend near the start. The star was sold separately."*
  (replaces "Shared failures are billed twice."). 03_02 keeps its entry; its client line can carry it
  in U2 if the read needs it.

## Units

### U1 — 02_04 goes dark

- Contract: `HasSun = false`, `PlanetCount` 13 (from 12), the sun fields left at their defaults; keep
  the rest. Scan ~200 seeds (two ships, ~5 min on the default workers), pin the widest passing seed,
  bake. The bake rewrites `Chapters/02/Job_02_04_Puzzle.asset` and `Answers/02_04.asset` in place, so
  the guid and the chapter slot stay.
- Manual entry: the fine print above in `Levels_en` (≤ 90 characters).
- If no seed passes, keep 02_04 lit and record it here.
- Exit: `ShippedJobs_MeetTheContract` green in the bake checkout with the new asset; the chapter
  order unchanged.

### U2 — 03_02 goes dark

- 03_02 was baked lit on 2026-11-30 (seed 26, 23 of 200 passing), so this is now a rebake, like U1:
  `HasSun = false`, `PlanetCount` 11 (from 10) in `PuzzleChapterThreeContracts`, rescan ~200 seeds
  (single ship, a few minutes), pin the widest passing seed, bake in place. If no dark seed passes,
  keep seed 26 lit. 03_02 is already enabled and listed by then, so the rebake keeps its guid and
  slot, and `ShippedJobs_MeetTheContract` checks the new asset.
- Exit: 03_02 bakes dark with one anchor, as the chapter 3 plan asks.

### U3 — the freelance slots (baked by the freelance plan)

- Two of `90_01`…`90_10`, one in the first half and one in the second (not in a row), each contracted
  `HasSun = false` with one extra planet; one single-ship and one fleet for variety; each client or
  cargo line says the star was sold. [Freelance jobs](../in-progress/freelance-jobs.md) wrote their rows and cards; [freelance launch](../in-progress/freelance-launch.md) U2 bakes them.
- Exit here: the two dark slots read right next to the dark story jobs (manual check).

### U4 — the map reads it (optional)

- A sold-star remnant on the map node (an authored marker shown when the job has no sun), so a dark
  system reads as deliberate, not broken. About half a day. Skip it if the headset read is clear
  without it.

## Manual check (headset)

1. 02_04 and 03_02 open with no sun and read as a different system, not a missing asset.
2. Both stay solvable and fair with one body less; time them.
3. The map node of a dark system reads as a sold star (with or without U4).
4. 02_04's card fine print fits and reads as the joke.
5. The lit jobs around them are unchanged (02_03, 02_05, 03_01, 03_03).
