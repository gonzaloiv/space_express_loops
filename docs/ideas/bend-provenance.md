# Bend provenance — idea

**Status:** idea · presentation · updated 2026-12-01 — answer "why did the ship move" on a continuous
field by cueing the discrete things: the bodies an edit changed and the path it moved.

**Related:** [the cube](../design/systems/cube.md) §Feedback · [core loop](../design/core-loop.md) §3

## The idea

The soft brush blends overlapping edits into one field, so a per-zone tint would teach a discrete
model the simulation does not have. Cue what is discrete instead:

- **Affected-body outline.** When the cube covers sources, outline or pulse the bodies whose scale
  actually changed. The outline is authored on `NodeBody` in the prefab: QuickOutline builds its
  materials at runtime, which the project rules forbid.
- **Commit delta.** On release, draw the pre-edit path faintly against the new one (~0.3 s), then
  fade. It competes with the live preview, so try it only if playtesters cannot tell what an edit did.

The baseline stays where it is (the start check and after a miss); keeping it on during shaping
clutters the field.

## Why not now

The field read is validated (2026-12-01), and the planets already visibly spread and scale. This is
polish for after launch, worth it if players ask which edit moved the line.
