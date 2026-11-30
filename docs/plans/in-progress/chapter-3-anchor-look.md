# Chapter 3 — the anchor look

**Status:** now · presentation · updated 2026-11-30 — anchored planets get clamps instead of a ring,
dressed in the body's own material. Group: [anchors](chapter-3-anchors.md) ·
[chapter 3 jobs](chapter-3-jobs.md).

**Related:** [plans board](../README.md) · [the cube](../../design/systems/cube.md) §Feedback

## Goal

The anchor's mark is a flat `FilledRing` in a fixed anchor colour: it reads as boring, and a ring is
the endpoint's language. Make the anchor read as **bolted in place**: four clamps gripping the planet,
in the same colour as the body (decided 2026-11-30).

## Decisions

- **Clamps, not a ring.** Endpoint planets wear route-coloured rings, so a ring on the anchor would read
  as an endpoint. Four staples around the planet do not.
- **The body's colour, not the route's.** An anchor bends every ship's path, not one route's. A route
  colour would claim an owner and blur it with the endpoints. The clamps wear the active body variant's
  material, so they share its texture, lighting, rim and tint, and the shape alone says "fixed".
- **One baked mesh.** `Models/Meshes/AnchorClamps.asset` (with spherical UVs), baked once in the editor
  and assigned to the existing `AnchorMark` renderer, so `NodeBody.anchorMarks` keeps its wiring.
- **Tint still wins** (fades, state dim), as it does on the body.

## Units

### U1 — the body colour (code)

- `NodeBodyMarks` holds the anchor and push marks so that `NodeBody` stays under 250 lines. When the
  body picks its variant, the clamps take that renderer's material. They are painted the body's colour,
  and a tint wins.
- Exit: fast tests show that the clamps share the body variant's material after each spawn and that a
  reused anchor resets.
- State: done. It compiles clean, and the RouteEndpoints and FieldPlanetLook tests pass.

### U2 — the clamps (asset)

- Bake `AnchorClamps.asset`: four staples (a tangent bar and two short legs each), in body-local units,
  sized from the planet sphere. Assign it to `AnchorMark` in `FieldPlanet.prefab`.
- Exit: the editor shows clamps on an anchored planet in 03_01.
- State: the code and asset are done.
  - The mesh holds four staples plus a bolt head, at 45° steps in the view (XY) plane. The legs run
    from r 0.40 to the bar at r 0.60, with a depth of ±0.07 and spherical UVs.
  - `AnchorMark` is a child of the planet root at scale 1. `NodeBody.body` is that root, so the clamps
    scale with the radius.
  - The visual check on 03_01 is pending.

## Manual check (headset)

1. An anchored planet reads as clamped in place, not as an endpoint.
2. The clamps match the body's look on each planet variant.
3. The clamps grey out with the planet on a fade and on the map.
4. A pooled planet that was an anchor looks normal in the next job.
5. Tuning: clamp size, thickness and contrast with the body read well from the seat.
