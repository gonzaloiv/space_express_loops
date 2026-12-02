# Dark systems

**Status:** now · space shaping · updated 2026-12-02 — U1 (02_05, seed 113) and U2 (03_02, seed
181) baked dark; `ShippedJobs_MeetTheContract` green; the card line is on the sheet (2026-12-02);
U4 waits. **Moved to the first update (2026-11-30):** it ships with the
[freelance update](freelance-update.md), whose `90_13` / `90_17` are the dark contracts;
the launch ten are all lit.

**Bakes:** off the editor — U1 and U2 ([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor),
`docs/tools/bake.ps1`).

**Related:** [plans board](../README.md) · [later chapters](../../ideas/later-chapters.md) (the idea) ·
[chapter 3 jobs](../../design/jobs.md) · [freelance board](../../solutions/flow/freelance-board.md)

## Goal

A system whose star was sold: the field without its biggest body. A variant like the edge sun, not a
lesson; it reads as the firm's greed (chapter 2 sells the fleet as green, and Slightly Used Stars Ltd.
deals in stars). Spread through the release so it is a recurring surprise, not one more freelance job.

## Decisions

- **No runtime code for U1–U3.** `HasSun = false` is a contract knob the bake supports:
  `PuzzleSourceCheck` checks the sun both ways, and the fleet tests already bake sunless fields. A
  dark row must also set `SunRule = Any`: `PuzzleSunRuleCheck.Matches` returns false for any other
  rule when there is no sun. `FieldPlanetSet` hides the sun; the map already falls back to the
  slot's centre for a field with no sun, which is where the field sits.
- **Convert, do not add.** Story jobs are converted, not inserted, so the 21-job count, the wire
  (`SectorWire`, keyed to solved counts), the ending and the play-order ids stay as they are.
- **Which jobs.** Not chapter 1: job 2 teaches the star and the act ends lean on it, so the chapter
  sets the norm a dark system breaks. Not 02_01 (Jim names the edge sun) nor 01_02. The fits:
  - **02_05, Slightly Used Stars Ltd.** (two ships, fan-out): the star dealer's own system has no
    star. Its cargo is already "two secondhand fusion cores (slightly dimmed)".
  - **03_02, Two Brothers, One Address** (anchor among decoys): baked lit (seed 26), so going dark is
    a rebake. It scanned well lit (23 of 200).
  - **Two freelance slots** in the update ten, `90_13` (fleet) and `90_17` (single). The
    [freelance update](freelance-update.md) writes their dark rows and bakes them (U3); nothing is
    rebaked here.
- **The story shows the sold star first.** If the board opens early
  ([board opens early](freelance-early-board.md)), a dark contract opens only after the chapter of the
  first dark story job: chapter 2 with 02_05, else chapter 3 with 03_02. `90_17` opens on either, but
  the two-ship `90_13` needs a two-ship dark job — only 02_05 — so U1 must ship with the update and
  `90_13` stays shut if 02_05 cannot bake dark (decided 2026-12-01).
- **A sunless field has one body less.** Give a dark job one more planet than its lit contract, so the
  total body count matches.
- **The line lives on the card.** A spoken line would need a clip; the manual entry's fine print is on
  screen. 02_05: *"One origin, two promises: find the shared start. The star was sold separately."*
  (78 characters; replaces "Shared failures are billed twice." and drops 02_01's "bend near the
  start" repeat). 03_02 keeps its entry; its client line can carry it in U2 if the read needs it.

## Units

### U1 — 02_05 goes dark

- Contract: `HasSun = false`, `SunRule = PuzzleSunRule.Any`, `PlanetCount` 13 (from 12); leave
  `SunPlacement` / `SunOnChord` as they are, they are unchecked once there is no sun. The 200-seed
  scan passed 161; seed 113 is the widest (window 0.533) and is pinned and baked. The bake rewrote
  `Chapters/02/Job_02_05_Puzzle.asset` and `Answers/02_05.asset` in place, so the guid and the
  chapter slot stay.
- Manual entry: the line above is in `Levels_en` and the chapter 2 table in
  [`jobs.md`](../../design/jobs.md) (line 286, 78 characters). Push the row to the line sheet before
  the next sync — a pull overwrites local `Levels_en` edits
  ([plans board](../README.md#open-tails)).
- If no seed passes, keep 02_05 lit and record it here. The board gate checks each trait apart, so
  the update's dark pair then opens after chapter 3 (on 03_02) instead of chapter 2. 02_05 did bake
  dark (seed 113, window 0.533).
- Exit: `ShippedJobs_MeetTheContract` green in the bake checkout with the new asset (met
  2026-12-01); the chapter order unchanged.

### U2 — 03_02 goes dark

- 03_02 was baked lit on 2026-11-30 (seed 26, 23 of 200 passing), so this was a rebake, like U1:
  `HasSun = false`, `SunRule = PuzzleSunRule.Any`, `PlanetCount` 11 (from 10). The 200-seed scan
  passed 29; seed 181 is the widest (window 0.503) and is pinned and baked in place. 03_02 is
  already enabled and listed, so the rebake kept its guid and slot, and
  `ShippedJobs_MeetTheContract` checks the new asset.
- Exit: 03_02 bakes dark with one anchor (met 2026-12-01), as the chapter 3 plan asks.

### U3 — the freelance slots (baked by the freelance plan)

- `90_13` (fleet) and `90_17` (single) are already dark on their contract rows (`HasSun = false`,
  `SunRule = Any`, `PlanetCount` 13 and 15; the [freelance update](freelance-update.md) U0). It writes
  their cards and bakes them. Bake the story's dark job first: the gate reads the baked asset, not the
  contract row.
- Exit here: the two dark slots read right next to the dark story jobs (manual check).

### U4 — the map reads it (optional)

- A sold-star remnant on the map node (an authored marker shown when the job has no sun), so a dark
  system reads as deliberate, not broken. This is the plan's only code: the map has no sunless marker
  today, and `HasCentredSun()` is also false for every edge-sun job, so the marker needs a "no sun at
  all" test (no `centreOnly` source), not `HasCentredSun`. About half a day. Skip it if the headset
  read is clear without it.

## Manual check (headset)

1. 02_05 and 03_02 open with no sun and read as a different system, not a missing asset.
2. Both stay solvable and fair with the sun gone and one more planet; time them.
3. The map node of a dark system reads as a sold star (with or without U4).
4. 02_05's card fine print fits and reads as the joke.
5. The lit jobs around them are unchanged (02_03, 02_06, 03_01, 03_03).
