# Collapsed body — the mechanic

**Status:** next · space shaping · updated 2027-01-02 — a tiny body with a huge pull, tried in two test
fields before any job uses it.

**Bakes:** off the editor — U3.

**Related:** [plans board](../README.md) · [the jobs](collapsed-body-jobs.md) ·
[broken bodies](../../solutions/bake/broken-bodies.md)

## Goal

Find out on the headset whether "size is not mass" reads and plays well, and whether it bakes. The body
attracts and answers the pinch like any planet; only its strength is out of proportion to its size.

## Units

### U1 — the body

- A `collapsed` flag on `PuzzleSource`, carried like `pushes` (`SourceSpecs`, `SourceSpec.Scaled`), and
  one strength multiplier in the sim settings. `SpaceShapingSession.BuildField` applies it; the radius
  stays small. A placeholder look is enough.
- Exit: fast tests cover the flag surviving `From` and `Scaled`, and a collapsed source pulling harder
  than a plain one of the same size.

### U2 — two test fields, on the headset

- Field A: one collapsed body among big decoys. Field B: one collapsed body beside a repulsor.
- The funnel must show before the first pinch. `LatticeWells` draws only the change from the start, so
  leave collapsed bodies out of the baseline, as repulsors are. `WellPull` caps depth at
  `maxFraction * gap`; add a depth rule only if the funnel looks shallow.
- Exit: the questions below are answered.

### U3 — one timed bake

- The `collapsed` count in the contract, seed, choice and validator, marked near the chord like an
  anchor. Scan 20 single-ship seeds and compare the time with the same brief without the body.
- Exit: pass count, widest window and time per seed noted here. If paths jump between steps near the
  body, note the step size it needs and what that costs.

## Headset questions

1. Does a first-time player look at the tiny body before the big ones?
2. Does the funnel read as deep before any pinch?
3. Does a small pinch move the path smoothly, or does it jump?
4. In field B, can you steer between the pull and the push, or is it luck?

**Go:** 1–3 yes, and seeds pass. If only 4 fails, the jobs plan drops 3-5.
