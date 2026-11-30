# Progression — how the game advances

**Status:** design · system · progression.
**Date:** 2026-10-23.
**Revised:** 2026-11-30.

**Related:** [vision](../vision.md) · [core loop](../core-loop.md) · [the cube](cube.md) ·
[lore](../world/lore.md) · [jobs](../jobs.md)

## Goal

How the game advances across jobs — and what gates it. The **full run** is the
store release's **21 story jobs** (chapter 1's seven, chapter 2's eight, chapter 3's six;
[release](../release.md)) plus freelance contracts (10 at launch, 10 in the first update), so progression is **in scope**. The competition
slice was chapter 1's seven jobs.

## Inputs

The player's **solves** — completing a job opens the next, and lights its cube.

## Rules

Two things: **what advances**, and **what gates**.

### Three layers

1. **The spine (what gates).** Solve job N → job N+1 opens. A linear *order* paces the run; you
   cannot wander into job 7 at minute one.
2. **The network (what you build).** The map *is* the company: solved cubes lit, current
   highlighted, locked dark. Every solve **grows the network**.
3. **The score (what you chase).** Per-job **stars** (the entropy left / eco rating, 1–3) plus a
   running total — *mastery*, separate from *breadth*.

So progression has **two axes** — breadth (light every cube) and depth (3-star each).

### The map — numbered nodes in a big universe

The **level selector** is needed: a field of nodes, one per job. The **cube** on the map is the
player's instrument, used to pick a node ([the cube](cube.md) §The map uses the same cube).

- A **big universe** (the bounded sector field) holds the nodes, one per job.
- Each node carries a **number** — the number *is* the order. The graph is **implied**, not drawn.
- **A level is a node on the map:** entering it brings its field into the play space, and its
  number/seed generates (offline) the puzzle's **own field** — the campaign map is the backdrop, the
  puzzle field is the play space.
- **Direct pick only (decided 2026-10-27):** the map is the only navigation; a fail restarts the
  job and a solve returns to the map, not Next. Solved and current nodes are pickable; locked nodes
  refuse visibly.
- **The last solve closes the run (decided 2026-11-11).** With every job solved, the map plays the
  ending — the whole network lit, the total stars, the title and Jim closing the episode — then it is
  usable again. A persisted flag keeps it to once per save, and once more when a longer run is added.
- **The first session skips the map (decided 2026-11-06).** On a fresh save the game opens straight
  in job 1; the map is first seen after job 1 (or on leaving it), so the player meets the cube before
  the map, and the map's enter is the same two-hand pinch inside the same cube
  ([the cube](cube.md) §The map uses the same cube).

### The learning path — the cube grows

One new lesson at a time; the seven-job order, each lesson and the retired several-zones rung are in
[jobs](../jobs.md) §The run and [chapters](../chapters.md) §Chapter 1. **To improve (2026-11-17,
headset):** job 4 is too hard for the move lesson — the solve asks for too fine a touch, so it reads as
precision, not "choose where". Widen its margin or simplify its field when the run is next tuned.

### The puzzle map

The **concrete run** — one row per job, with its brief fields, archetypes, field and lore skin — is in
[jobs](../jobs.md). This doc sets the advancement shape; jobs is the specific development of it.

### The company is lore only

No economy, no fleet management, no unlocks: progression is the **lit cubes + stars**, and the fiction
is in [lore](../world/lore.md) §The progression and [vision](../vision.md) §5.

## Feedback

- The map visibly **fills** as you go — that filling *is* the progression feel.
- Stars per job; a running total.

## Failure

None — progression never blocks a run on a score (see Open).

## Tuning — the shape

**The full run is 21 story jobs** (7 + 8 + 6), a few minutes each. The curve rises by **scramble**,
**planet count** and **depth** ([jobs](../jobs.md) §The run — the mechanics, "The ramp is three dials").
Solution cost is not a dial: the budget is derived from it, so raising it raises the bar with it.

**Entropy is derived, not hand-set** — the budget and star rule is in [core loop](../core-loop.md) §3,
and which jobs fail or grade is in [jobs](../jobs.md). The field sets the absolute cost and how hard it
is to read.

### Variation axes

The verb is always the **scale**; the fields vary by planet count, well depth and layout, ships, depth,
field shape, sun and edit role, while difficulty is the three dials (scramble, planet count, depth).
The dials and the per-job shape are in [jobs](../jobs.md) §The ramp and §The shape.

## Persistence

What saves between sessions is **player progression** — the stars / cubes solved — **not** the
in-level state. The field is baked, so a run is rebuilt from its baked field rather than saved
mid-flight (the seed is authoring-only).

## Open questions

- **Star-gating?** No, in the demo — never block a run on a score. Stars feed a rating, or unlock
  *cosmetics / bonus* later.
- **The rungs.** Re-analyze the learning-path order and count
  (scale → centre → clear → move → multi-zone → assist → capstone) after the run shape settles; the current
  order is the working shape, not final.
- **Entropy legibility.** The budget is derived from the bake's best solution; the player never sees
  that reference. Can they track spent vs remaining well enough from the readout?
- **Run length.** The target is ~3 minutes a job (21 story jobs); measure minutes per job on the
  headset in the timing pass before upload.
