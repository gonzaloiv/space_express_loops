# Playtest — job 1's cube in front

**Status:** now · space shaping · updated 2026-12-28 — turn job 1's field half a turn, so the cube
sits on the player's side of the sun. U1 and U2 are in; the headset check
remains.

**Bakes:** off the editor — U2 ([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor)).

**Related:** [plans board](../README.md) · [jobs](../../design/jobs.md) §The sun in the first jobs

## Goal

The first thing a new player reaches for is close and in plain view. Today the cube is 22 cm behind the
sun.

## Decision — turn it, do not scan a new one

- The flight depends only on distances between bodies, so half a turn around the vertical axis through
  the field's centre (`Vector3.zero`) keeps seed 141 and the same planets. The rebake still searches
  again with the current code, so the answer changed a little (see U2). A half turn also keeps the cube's box aligned.
- The ship then flies left to right, and the two planets now nearest the player go to the back.
- A new level is the fallback. Single-ship seeds are cheap to scan (about 1 s of CPU each), but nothing
  checks for "cube in front" yet, so it needs a new rule as well as a new seed.

## Units

### U1 — the turn

- Add `HalfTurn` (bool) to `PuzzleJobContract`
  (`Assets/_Game/Features/PuzzleCreator/Bake/Data/PuzzleJobContract.cs`) and set it on `01_01`
  (`.../Bake/Data/PuzzleJobContracts.cs`), so a later rebake keeps it. Do not map it in `CreateSeed()`:
  the search runs on the unturned field.
- Add a helper under `Assets/_Game/Features/PuzzleCreator/Bake/Domain/` that turns a position half a
  turn about the vertical axis through `Vector3.zero` (negate x and z, keep y). In
  `PuzzleTestSetBuilder.BuildJob` (`.../Editor/PuzzleTestSetBuilder.cs`), after `FindJob` and before
  `SaveAnswer`, apply it to `result.Puzzle` and `result.Solution` when `job.HalfTurn`. It moves
  `origin`, `destination`, `zoneCentre`, `frames[].centre`, `sources[].home`, `ships[].origin` and
  `destination`, and `PuzzleZone[].centre`; scales, sizes, `captureRadius`, half-extents and names
  stay unchanged. Do not turn the planets earlier, since the search could then pick another run.
- Exit: a Creator EditMode test turns a copy of a baked job and its answer, and the replay still
  arrives; turning twice gives the original positions back.

### U2 — rebake 01_01

- Commit the code and merge it into `bake`, run `docs/tools/bake.ps1 -Job 01_01 -Mode bake`, and bring
  the job and its answer back through git. The slot is already listed and not `Pending`.
- Exit: the cube frame and answer zone are at z ≈ -0.220 and the origin and destination are turned
  too; the seed is still 141 and the goal line is kept (`GoalLineKey` on the contract);
  `ShippedJobs_MeetTheContract` is green.
- Baked 2026-12-28: cube size 0.117 (was 0.076), answer scale 1.516 (1.529), window 0.251 (0.231),
  budget 1.548 (1.587), routes 1 (2).

## Manual check (headset)

1. Start job 1: the cube is in front of the sun, and both hands reach it without crossing the sun.
2. The opening flight still crashes into a planet you can see.
3. The goal line still points at the right planet, and its words match that planet's colour.
4. The ship's line, the cube and the goal prompt do not cover each other.
5. Solve it: the flight arrives and Jim's lines still fit what happened.
