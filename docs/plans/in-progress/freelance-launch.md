# Freelance — the launch ten

**Status:** now · space shaping · updated 2026-12-01 — U1 in: the 21 keys are on the remote sheet and
`PuzzleFreelanceKeyTests` is green. U2 is 10/10: all ten are baked, enabled and listed. U3 plays them
on the headset. U4 in: `90_05` reseeded to 104 (edge sun, window 0.176), baked and merged
(`5e71a8b9`); its headset check remains. 90_04/90_09 lit cargo on the remote sheet (2026-12-02). The rows, chapter, exit and card keys are in ([freelance board](../../solutions/flow/freelance-board.md)), and so is the
track ([track](freelance-track.md)).

**Bakes:** off the editor — U2 and U4 (a seed scan and a bake per slot, ~2 attempts each)
([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor), `docs/tools/bake.ps1`).

**Related:** [plans board](../README.md) · [freelance board](../../solutions/flow/freelance-board.md) · [track](freelance-track.md) ·
[first update](freelance-update.md) · [release](../../design/release.md)

## Goal

Ten freelance contracts that play well, open on the map after the story's ending, ready for the
6 Dec build.

## Decisions (carried from the jobs plan)

- **Three commits per slot** ([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor)):
  1. On `our-space`, pin the passing `Seed` (`Attempts = 1`, still `Pending`) and merge it into `bake`.
  2. On `bake`, bake and commit the job asset, the answer and their `.meta` files, then merge back.
  3. On `our-space`, in one commit, clear `Pending` and list the slot in `Chapters/90.asset` in play
     order.

  The contract file is edited only on `our-space`, and a bake commit never carries `Chapters/90.asset`.
- **Fleets first.** `90_06`–`90_10` are two-ship slots and the slow scans; start them first.
- **All ten lit (changed 2026-11-30).** The story does not introduce a sunless system before launch,
  so `90_04` and `90_09` are no longer dark; the dark pair moves to the
  [update](freelance-update.md) with [dark systems](../../solutions/bake/dark-systems.md).
  Rewrite their rows like their lit neighbours:
  - `90_04` (single, Curve): `HasSun = true`, `SunPlacement.Centre`, `SunRule.NoSunAnswer`, one planet
    fewer (the dark extra goes).
  - `90_09` (fleet): `HasSun = true`, `SunPlacement.OffCorridor`, `SunRule.NoSunAnswer`, one planet
    fewer. Keep the fan-out relation and Curve from `cec6700c`.
  - Their cards say "star sold separately": write new lit cargo lines for both (client
    "Slightly Used Stars Ltd." may stay), on the **remote sheet first**, then pull. The dark cargo
    lines move to `90_13` / `90_17` in the update.
  - Drop any pinned dark seed: the lit rows need a fresh scan.
- **90_03 exception (2026-11-30).** The launch Clear single uses `SunRule.OutOfZone`, not
  `NoSunAnswer`: a centred sun plus Clear could not meet `NoSunAnswer` at a fair window (the 200-seed
  best was 0.055). It follows 01_03's Clear rule; the other singles keep the centred-sun rule ([freelance board](../../solutions/flow/freelance-board.md)).
- **90_05 on an edge sun (2026-12-01, replaces the 2026-11-30 exception).** It shared 01_05's brief
  and seed (140, centred sun) at a `0.020` window, four times tighter than the `0.080` that made job 4
  a retune. U4 rescanned it: `OffCorridor` sun, Spiral, 10 planets, two zones, `MinScaleDelta 0.15`.
  Seed 104 passes at window `0.176`, scale delta `0.229` (`Answers/90_05.asset`); the edge sun also
  sets it apart from 01_05's field.
- **Lit cards for 90_04/90_09 (local 2026-11-30, remote pending).** The English cargo values are now
  "two secondhand cores, star included" (`90_04`) and "two ships, one system, star included" (`90_09`);
  the clients stay Slightly Used Stars Ltd. Put the same two values on the remote sheet before the next
  pull. The old dark lines move to the update: `90_09`'s "two ships, one system, star sold separately"
  → `90_13`; `90_04`'s "two secondhand cores, star sold separately" → `90_17`.
- **Retune scans are 100 seeds (2026-11-30).** The loosened rows are easier; scan 100 and take the
  widest pass; go back to 200 only if a slot finds none.
- **Wire the chapter with its first slot.** An empty chapter `90` must never reach the map, so it joins
  `postStoryChapters` (`Chapters/LevelSelector.asset`) in the same commit that lists the first baked
  slot.

## Units

### U1 — the sheet keys (done 2026-11-30)

- The 21 keys are on the remote Levels sheet; a pull preserves them. `PuzzleFreelanceKeyTests` is green,
  including the absent-key assertions.

### U2 — scan, pin, bake and list the ten (off the editor)

- Per slot: `bake.ps1 -Job 90_xx -Mode scan -Seeds 200`, then the three commits above
  (`-Mode bake` on `bake`).
- Progress (2026-11-30): 10/10 baked and listed — `90_01` 121, `90_02` 268, `90_03` 86, `90_04` 66,
  `90_05` 104, `90_06` 167, `90_07` 171, `90_08` 82, `90_09` 66, `90_10` 0. `90.asset` lists all ten
  in play order; `90.asset` is in `postStoryChapters` (`7d416771`). `bake` = `our-space` at
  `2923595c`.
- Next, in order:
  1. ~~Settle the loosened rows.~~ Done: committed `de95bf36`; the exceptions and the 100-seed
     retune rule are recorded above.
  2. ~~Clean the bake checkout.~~ Done: the stray mp3 `.meta` and `ProjectSettings` changes are
     discarded.
  3. ~~Fleets: `90_08`, `90_09` (now lit), `90_10`.~~ Done: seeds 82, 66, 0.
  4. ~~Singles: `90_03`, `90_04` (now lit), `90_05`.~~ Done: seeds 86, 66, 140 (`90_05` later
     rescanned to 104, U4).
  5. ~~Run `ShippedJobs_MeetTheContract` and `PuzzleJobChapterTests` after each enable.~~ Done; the
     final run is 6/6 (with `PuzzleFreelanceKeyTests`).
  6. Keep the progress line above current: slot and seed.
- Keep pin commits to the contract file only (the `90_01` pin also carried docs, a test and
  `ProjectSettings`).
- Exit:
  - `Chapters/90.asset` lists the ten in play order on `our-space`.
  - `Chapters/LevelSelector.asset` has `Chapters/90.asset` in `postStoryChapters`.
  - `ShippedJobs_MeetTheContract` and `PuzzleJobChapterTests` are green after each enable commit.
  - The fast and Persistence suites stay green.

- **Review (2026-11-30) — applied:** U2 meets its exit: ten baked, ten answers, `90.asset` in play
  order (guids match the slots), pins and answers agree. The review items:
  1. **`90_05` is 01_05 (kept).** Tried a Ring field (best window 0.000) and a fresh Spiral (0.010);
     the 01_05 field at 0.020 is the fairest, so it is kept as a deliberate repeat. **Superseded
     2026-12-01:** U4 rescanned the slot to seed 104 (edge sun, window 0.176).
  2. **`90_01`/`90_02` nudges fixed.** `90_01` reseeded to 121 (scale 0.30); `90_02` is back on its
     Ring field at 268 (scale 0.22), both at `MinScaleDelta = 0.15`. See the check below.
  3. **`90_10` seed 0** is a real scanned pass; the contract row carries a comment saying so.
  4. **Lit cards:** the local cargo reads "star included" for `90_04`/`90_09`; the remote sheet still
     needs the two values before the next pull.

- **Check of the retune (2026-11-30) — resolved.** The `window: 0` on the retuned `90_01`/`90_02`
  was a bake bug, not knife-edge fields: `PuzzleTestSetBuilder.BuildOne` saved the job asset before
  the answer, and on a rebake `SaveVariant` copies into the existing asset and destroys the baked
  puzzle, so the window measured a destroyed object as 0. Every rebake stored 0 (`02_07`, `02_09`,
  `90_01`, `90_02`); first bakes were right. Fixed in `5bcd10db` (answer first).
  - `90_01`: seed 121 kept; its real window is 0.44 (the best of 9 passes at `MinScaleDelta`
    0.15), scale delta 0.30.
  - `90_02`: back on its Ring/`NoSunAnswer` row with `MinScaleDelta` 0.15 (`0942efd9`); scanned
    200, pinned 268 (window 0.49, scale delta 0.22; the only other pass was 0.025).
  - `02_07` and `02_09` rebaked at their seeds: fields unchanged (they only gain the default
    `pushes` field), windows now 0.397 and 0.246, as their scans said (`2923595c`).
  - Rule for every rescan: read the scan's `window` before pinning; under 0.02 is not a pass for a
    contract.
- Process nit: `c59d0408` set `Seed = 0` on three enabled slots before the new pins, so between
  that commit and `8a30d275` the shipped check saw pins that disagreed with the assets. Keep a
  retune's pin and contract edit in one commit.

### U3 — play and tune on the headset

- Play each slot. If one is not fun or fair, change its seed or field and bake the same slot again
  (~2 attempts a slot) with the same three commits.
- Then the manual check below and the timing pass. The build and upload follow the release plan.
- Exit: the manual check passes and five contracts are timed.

### U4 — rescan 90_05 (off the editor)

**Landed 2026-12-01:** brief 1 passes: seed 104, window 0.176, scale delta 0.229, start 0.142 (12
contract passes). Baked; `ShippedJobs_MeetTheContract` green on the bake checkout. The job asset and
answer are merged into `our-space` (`5e71a8b9`).

- Keep the slot's lesson (a two-zone single, `Zones = 2`, `Translatable`), change the field. Reset
  `Seed = 0` for the scan (`PuzzleJobSeedScan` scans from the contract's `Seed`), add
  `MinScaleDelta = 0.15f` (the cube must scale, as in `90_01`/`90_02`), and try in order, 200 seeds
  each (seeds 0–199; 200 not the 100-seed retune, because the bar is 0.15 and there are three briefs;
  a single-ship seed is ~0.9 s, so minutes per brief):
  1. **Edge sun:** `SunPlacement = OffCorridor` (the freelance norm), keep `OutOfZone`, 10 planets,
     `Spiral`. The corridor is picked without the sun, then the star is placed at the rim; the scan
     decides whether that widens the window.
  2. **Cluster** (01_06's shape), edge sun.
  3. **12 planets**, edge sun, the better of the two shapes.
- Pass: window `≥ 0.15` (job 4's target) and `0.15 ≤ scale delta ≤ 0.5` (the cube reaches it). Read the
  scan's `window` before pinning (U2's rule).
- Fallback if no brief passes: set `Zones = 1` and give the slot another single-ship brief for launch
  (not a two-zone single), and leave the two-zone single to the update's `90_12` (12 planets, two
  zones, two routes).
- Same slot, already listed (`Pending = false`): pin, bake on `bake`, merge back; `90.asset` does not
  change and there is no third commit. Run `ShippedJobs_MeetTheContract`. Update this plan's U2 pin
  list and the `90_05` exception ([freelance board](../../solutions/flow/freelance-board.md), sun placement).
- Exit: `90_05`'s window is `≥ 0.15` with a scale delta in `0.15–0.5`, and it plays fair on the
  headset.

## Manual check (headset)

1. Before the ending, there is no fourth system and no freelance stars, and coverage reads the story's
   count.
2. Solve the story's last job: the ending plays once, and the map does not jump or flash when it
   returns.
3. On the next map, the freelance system appears with all ten open, and the pulse is on `90_01`.
4. No Jim line or card on entry. The map card shows `JOB 90-xx`, client and cargo, and no manual rule.
5. Enter a contract and use the Exit gesture: it returns to the map without a star.
6. Solving a contract returns to the map and stamps stars. The tally survives a restart.
7. A failed contract restarts in place, still offers Exit, and no clip delays the return.
8. Coverage and the wire stay story-only after a freelance solve.
9. All ten slots breathe as open while only `90_01` pulses; it reads as ten open contracts.
10. Time five contracts: about 1.5 min each.
