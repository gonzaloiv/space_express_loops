# Freelance — the launch ten

**Status:** now · space shaping · updated 2026-11-30 — U1 in: the 21 keys are on the remote sheet and
`PuzzleFreelanceKeyTests` is green. U2 is 10/10: all ten are baked, enabled and listed. U3 plays them
on the headset. The rows, chapter, exit and card keys are in ([jobs](freelance-jobs.md)), and so is the
track ([track](freelance-track.md)).

**Bakes:** off the editor — U2 (a seed scan and a bake per slot, ~2 attempts each)
([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor), `docs/tools/bake.ps1`).

**Related:** [plans board](../README.md) · [jobs](freelance-jobs.md) · [track](freelance-track.md) ·
[first update](../backlog/freelance-update.md) · [release](../../design/release.md)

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
  [update](../backlog/freelance-update.md) with [dark systems](../backlog/dark-systems.md).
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
  best was 0.055). It follows 01_03's Clear rule; the other singles keep the jobs plan's rule.
- **90_05 exception (2026-11-30).** The two-zone single mirrors 01_05 (`OutOfZone`, one blocker,
  10 planets, two zones) at seed 140, the taught field; its 0.020 window is the taught job's. A fresh
  field scanned at 0.010, so the taught field is the fairer one; it is a deliberate repeat.
- **Lit cards for 90_04/90_09 (open).** The rows are lit, but the local cargo values are still the
  dark ones. Write the new lit cargo lines on the remote sheet, then pull; the cards read "star sold
  separately", and the dark cargo lines move to `90_13` / `90_17` in the update.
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
- Progress (2026-11-30): 10/10 baked and listed — `90_01` 85, `90_02` 24, `90_03` 86, `90_04` 66,
  `90_05` 140, `90_06` 167, `90_07` 171, `90_08` 82, `90_09` 66, `90_10` 0. `90.asset` lists all ten
  in play order; `90.asset` is in `postStoryChapters` (`7d416771`). `bake` = `our-space` at
  `cfd79c06`.
- Next, in order:
  1. ~~Settle the loosened rows.~~ Done: committed `de95bf36`; the exceptions and the 100-seed
     retune rule are recorded above.
  2. ~~Clean the bake checkout.~~ Done: the stray mp3 `.meta` and `ProjectSettings` changes are
     discarded.
  3. ~~Fleets: `90_08`, `90_09` (now lit), `90_10`.~~ Done: seeds 82, 66, 0.
  4. ~~Singles: `90_03`, `90_04` (now lit), `90_05`.~~ Done: seeds 86, 66, 140.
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

### U3 — play and tune on the headset

- Play each slot. If one is not fun or fair, change its seed or field and bake the same slot again
  (~2 attempts a slot) with the same three commits.
- Then the manual check below and the timing pass. The build and upload follow the release plan.
- Exit: the manual check passes and five contracts are timed.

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
