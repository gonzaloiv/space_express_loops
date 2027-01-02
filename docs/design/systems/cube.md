# The Cube (the instrument)

**Status:** design · system · cube.
**Date:** 2026-10-23.
**Revised:** 2027-01-02.

**Related:** [vision](../vision.md) §3 · [core loop](../core-loop.md) · [jobs](../jobs.md) §The run — the brief ·
[glossary](../glossary.md)

## Goal

One instrument, one view. The cube is the **instrument**: a tangible MR tool you **move** over
the bubble; the space **inside** it scales reality/the field — it transforms the zone it covers.
There is no Map/Sculpt mode split, and the whole map stays visible in the background — overview and
detail at once, no transition. **The cube's size is the aperture:** it sets the *scope* of an edit
(how many planets and lattice cells one two-hand pinch touches), not its precision; the two-hand
pinch sets the magnitude. The level sets the cube's size; resizing is deferred (it works, but the explanation is not
ready).

**One gesture, two roles.** A two-hand pinch inside the cube changes the space and the bodies at once:

- it stretches the **metric** — a shrunk zone is a **shortcut**; simulated: inside a zone the ship's position step is
  divided by the zone's factor (`TrajectoryIntegrator.Step`, `StepDivisor`), so a shrunk zone carries it
  further per step. Its velocity is not scaled: the zone does not make the ship faster; wells do
  (gravity assists, [core loop](../core-loop.md) §3);
- it **spreads and scales** the covered planets: a grown planet is heavier (`mass ∝ radius³`) and bends
  the path more; a shrunken planet is a **smaller obstacle** and can clear a path it was blocking.

The path bends because the planets moved and changed; the field and the trajectory are computed from the
result ([core loop](../core-loop.md)). **Grow to bend, shrink to clear** — the direction of the same
gesture chooses the role. With several cubes, one can shrink an obstacle while another grows a well: a
clear and a curve in one solution.

**Honest framing.** The physics is Newtonian gravity — `SpacetimeField` is inverse-square, a source is
position + radius + strength. A **sun** is a source too: it sits at the field centre or its edge, is scalable by
its centre by default, and is never a run endpoint. Relativity is the **language and the fiction**, not
a simulation:
do not simulate Einstein's field equations. The test for any new effect is whether it changes what the
player *decides*, not the number they read after solving.

## Inputs — the two gestures (taught in order)

| Gesture | Trigger | Effect |
|---|---|---|
| **The scale** | a two-hand pinch **inside** the cube | scales the space *and* the content: the metric stretches (a shrunk zone is a **shortcut**), the planets **spread** and **scale** — a grown planet deepens its well and bends the path, a shrunken planet is a smaller obstacle and can clear it |
| **The region** *(move at job 4; resize deferred)* | grab the cube's **edges / corners** | **moves / resizes** the cube — sets *where* you work; the soft brush blends several zones |

**Multiple scales are the way.** The player scales **several** zones, and the soft brush blends them
into one field — the core of the verb, not a later unlock. One zone can clear an obstacle while another
grows a well: the same gesture with two roles. The region's size must stay **separate from the scale** —
coupling them is the bug.

**The map uses the same cube (decided 2026-11-07).** The selection map's cube is this cube. A two-hand pinch
inside it grows the selected job's diorama, and past a threshold the job is entered; shrinking does
nothing there. A one-hand grab on its frame slides it over the map (X-Z only) and snaps it to the
nearest job on release; the map stays still and the fields fade in around the cube as it travels.
A locked job lets the pinch start but stops it early and refuses. The map never teaches the move:
the next job is preselected, so moving is optional until job 4 teaches it.

**The brief selects the gestures.** A fixed level locks the move, a locked frame locks the resize, and
the scale inside the cube is always available. A cube that cannot move rests as a **whole, dim
outline**; a movable cube rests with **corner brackets**, which read as handles (decided 2026-12-02,
after 02_01's fixed cube looked like the movable ones). In chapter 1's seven-job run, several zones arrive with the
movable cube ([jobs](../jobs.md) §The run — the mechanics). The game never shows a move
count.

## Rules

- **Soft brush.** The cube's influence falls off at the edges so neighbouring zones blend; a hard
  edge would tear the mesh. The falloff lives **inside** the frame — nothing outside the cube changes —
  and eases in and out (a smooth ramp with rounded corners, decided 2026-11-09), so the lattice bends
  as a gradient. The physics and the lattice share the one profile (`SpaceZone.InsideFactor`): the
  grid never shows a warp the ship does not fly through.
- **The field is derived, never edited.** The player scales the space and the content; the field,
  lattice and trajectory are computed from the result.
- **Planets stay the field's sources.** The *verb* changes, not the physics (`SpacetimeField`,
  `TrajectoryIntegrator` stand). Scaling the content changes the field for free through the existing
  `mass ∝ radius³` rule.
- **The sun is scalable by default.** It sits at the field centre or its edge and is never an endpoint. A cube
  containing its centre scales it; a level can lock it (`fixedMass`), pinning min and max scale to the
  baked radius. Job 1 has a sun the cube does not cover; the centre (job 2) makes it the lesson with the cube
  over its centre; after that it is a normal source.
- **A translatable level starts the cube at the centre.** The solution includes an off-centre zone, so the
  move is required; the player chooses where to work.
- **Planets cannot fuse.** The separation constraint (`SourceConstraints`, 1.2 × the sum of radii,
  applied on every recompute) pushes any overlapping pair apart, so a zone transform can never merge
  two planets — but the constraint can *fight* the cube's intent, so the player must see the planets
  separate.
- **The same hand travel on every cube (decided 2026-12-29).** The scale follows how far the hands move,
  not the ratio of their gaps: about 15 cm takes any cube from 1× to 1.8×, whatever its size or where
  the hands start (`CubeScaleSettings.Travel`). A ratio made small cubes the coarsest. The map's
  cube keeps a short travel: entering a job needs no precision.
- **Shrinking fits the room between the hands (decided 2026-12-31).** Hands can always open further but
  close only until they touch, so on a small cube (90_03) the full 7.5 cm to the minimum was not there.
  When the hands start too close, shrinking uses the gap they have (down to `HandsTogether`, 3 cm) to
  reach the minimum, never coarser than `MinShrinkTravel`. Hands that start wide keep the full travel.
- **The verb is continuous.** The cube is apply-anywhere; no discrete steps, no move counts.
  Discreteness lives only in authoring ([vision](../vision.md) §8).
- **No undo in the release** ([core loop](../core-loop.md) §3): reset is the only way back.

## Feedback

- The mesh **starts flat and warps only with the player's zones** — the planets' wells are not drawn,
  so any local bend reads as something the player did. Entropy is read from the **in-field bar** and the
  room's strain ([core loop](../core-loop.md) §3), not a lattice tint: the zone warp already owns the tint. A field-wide stress (rim or pulse) is optional and
  needs its own channel; the lattice spans the run (sized from `origin`→`destination`).
- While the pinch is in progress the **frame stays fixed** and the **inner volume** scales with the
  hands: the content it covers spreads and grows, the fill follows the hand scale (the throb is only an
  accent), and the trajectory preview follows. The volume, not the frame, is the thing being scaled.
- The planets visibly **spread and scale** — grow to bend, shrink to clear; the sun scales by its centre
  unless the puzzle locks it. A locked sun holds its mass and reads as fixed, so covering it with the cube
  does not look broken.
- The cube keeps a **committed check lamp** after landing — it shows the last check's outcome until
  the next edit. A locked gesture or an over-budget scale **flashes the frame** instead of failing
  silently.
- A pinch that leaves its region at the same scale **spends nothing, adds no command and does not
  launch**: the frame flashes and the message reads "NO CHANGE". Empty space and a locked body are
  still real edits — a zone warps the metric wherever it sits, so it spends and bends any ship that
  crosses it. A planet only moves or scales when its centre is inside the cube, and a zone never pulls
  planets.
- The cube may not cover a ship's origin or destination, but the keep-out is only the cube's own box
  (the zone does nothing on or outside its faces), so the frame can sit closer than the old falloff
  band allowed. A refused move shows **one red copy of the frame** at the hand while it stays blocked;
  the protected planet pulses danger once, and the real cube stays at its last valid spot.
- The job opens with the **start check**: the ship flies the initial field and fails (the tutorial's
  start crashes into the blocker). The **trajectory line** previews **live while shaping**, in a
  pending state rather than the checked result, then takes its result on landing. The ship launches on
  each completed pinch after that ([core loop](../core-loop.md) §2).
- The prediction's **end dot warms and grows only on `noGrade` jobs** (1–2), where it teaches "closer
  is warmer"; on graded jobs it stays neutral, so the route end says where the run ends, not how close
  it is.
- **One colour per route.** A ship's line, its baseline and its endpoint planets share one route
  colour, the planet body and its ring both; single-ship jobs are one route. On the map the endpoints
  stay neutral. The line ends in
  the outcome — arrive, crash or miss — so the result reads at the end of the route, not across the
  whole line. The pending preview is the route colour dimmed, so the routes still read while shaping.
- **Endpoints read by a marker.** The origin and the destination each carry a small diamond (a cube
  on its corner, turning about the vertical) under the planet, in the route colour (decided
  2026-12-02, replacing the flat rings); a shared endpoint is a neutral interchange ring with one pip
  per route colour. On the
  map the pips stay neutral, so their count still reads as a station's notches at diorama size.

## Failure

None. The tool has no fail state; the only hard fail is **spending the full entropy budget** before a
solve ([core loop](../core-loop.md) §3), and the job-1 tutorial is exempt.

## Tuning

- **Pinch forgiveness (2026-11-10).** The cube is ~12 cm in the room, too small to put two pinches
  inside. The grab volume is 1.5× the frame, and two hands scale when the point between them is on
  the cube (content + 50% margin). A locked frame has nothing to resize, so two hands always scale.
  The margin is for scaling only: one hand moves the cube only when its pinch starts inside the frame
  (decided 2026-11-15). The zone itself does not change: forgiveness is input only. Tune the collider size and
  `scaleMarginFraction` on `Cube.prefab`.
- Falloff width (soft-brush blend) — tune in the lab.
- **Holding never spends (2026-12-28).** A two-hand scale ends only when the player lets go. While the
  hands are away (down to the lap) the scale freezes; back near the cube, it carries on from there.
  "Away" is wider than where a scale starts: `scaleReachFraction` (2, about 16 cm from the centre of
  job 1's cube), because stretching with one hand carries the point between the pinches off the cube.
  With the start margin the cube stopped halfway through a stretch.
- **Follow and release** are three knobs on `Cube.prefab` (`CubeGrabListener`, Scaling). `FarSecs`
  (0.05) is how fast the cube catches up when far from the hands' scale; `NearSecs` (0.2) steadies it
  close to them (a gap under 0.05). A lower value lets the hand's tremble and the opening fingers through. `ReleaseSecs` (0.3, was 0.15) is how long the pinch must stay open before a scale commits or a one-hand move ends.
  The scale holds during that delay.
- **A lost hand is not a release (2026-12-28).** The SDK drops a hand that loses tracking and takes it
  back only on a new pinch on the cube, so a scale under way reads the hands themselves
  (`CubeHeldHands`): it waits while a hand is not tracked and carries on if it comes back pinched.
  The one-hand move follows the same rules since 2027-01-02 (`CubeMoveGesture`).
- Entropy bar — the in-field bar's drain, band marks, last-edit segment and the line below zero; do not reuse the lattice tint.
- Inner volume fill — follow the hand scale; use the throb only as an accent.
- Sun radius and mass — scalable by its centre by default; a puzzle can lock it if the bake finds
  scaling trivializes the level.

## Open questions

- **Mesh-only future:** dropping planets entirely would be a purer tool, but it discards the
  verified puzzles — **not the release**.
- Multi-zone solutions: the search and bake are a separate plan; the region/scale decoupling is
  settled — they stay separate.
- **Resize explanation:** the mechanic works, but it needs a reason before it enters the run — a cost
  rule, or a field where the pieces must change together. It is not a lesson yet (2026-11-25); rotate
  follows it ([chapters](../chapters.md)).
