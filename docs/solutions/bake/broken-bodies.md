---
title: Broken bodies — anchors and repulsors as source flags, in the field and the bake
date: 2026-12-01
category: bake
module: space-shaping
problem_type: design_pattern
applies_when:
  - Adding a body that behaves differently from a planet (fixed, pushing, decor)
  - Baking a fleet whose field carries bodies
  - Drawing a body's effect on the lattice before the player edits
  - Deciding which pinches to refuse
tags:
  - anchors
  - repulsors
  - fleet
  - lattice
  - bake
---

# Broken bodies — anchors and repulsors as source flags

## Context

Chapter 3 (*the damage*) shows the Wrap's spend as broken bodies: **anchored** planets the cube cannot
change, and **repulsors** that push instead of pull ([glossary](../../design/glossary.md)). Six jobs
ship them, from single-ship anchors to a three-ship capstone with an anchor and a repulsor (03_06,
seed 9).

## Guidance

**A body is a flag on a source, not new physics.** An anchor is a source with a fixed mass that a
zone does not scale; a repulsor is a source with a negative `Strength`, which `SpacetimeField` already
repels. The field, the integrator and the save need nothing new; the work is in the bake's choice, the
look and the validator.

**Draw a repulsor's bump before the first pinch.** `WellPull.Toward` returns zero for a non-positive
strength: use `|Strength|` for the depth, reverse the direction, and cap a push by its distance, not by
the pull's `maxFraction * gap` (near zero at the surface, so the push would be flattest where it is
strongest). `LatticeWells.changeOnly` draws `drawn − baseline`, so zero the repulsors in the
**baseline** copy, never in `BuildField`, or the bump stays hidden until the player edits.

**Refuse only a pinch that changes nothing.** A zone warps the metric anywhere inside it, so empty
space, an anchor and a fixed sun are real edits: they spend and warp. A pinch is refused only when the
region's scale is unchanged (cost 0 within an epsilon). Gating on "covers a planet" would lie about the
field.

**In a fleet, choose the anchor by rank; do not tune the second pass.** An anchor that sits on a ship's
chord breaks every rescue, so a fleet with an anchor often bakes `NoSolution`. The body-aware choice
(`PuzzleMultiShipSearch.FindBody`, the anchor rank in `FleetBodyPass`) tries each eligible anchor and
keeps the set whose runs still rescue; that baked the full capstone where simplified contracts and
second-pass tuning did not.

**Recompute the cube range after marking bodies.** An anchor caps what the cube may scale;
`ConfirmZone` calls `PuzzleCubeRange.Apply` after `MarkBodies`, so the second pass and the shipped
field agree.

**Size a body-fleet scan from its own probe.** A body brief runs a second probe on the marked field:
~150 s CPU a seed for three ships, against ~132 s for the pristine pass
([scan timings](seed-scan-timings.md)).

**Tell the bodies apart by shape alone.** An anchor is a broken rock (`AnchorRock.fbx`); a
repulsor is a **spiked** body, its spikes pointing out (`Models/Repulsor/Repulsor.fbx`, the
LowPolySpace pack's `Asteroid_3_6` with baked contact shadows; the `Repulsor` child of
`FieldPlanet.prefab`, scale 1.7 so its core matches a planet). Both wear the plain planets' colour
(white base, no rim, no emission) over their own baked albedo and normal: the models differ enough
that a dark rock or a glowing pale body only made them look foreign (changed 2026-12-02; before, the
rock was dark and the repulsor pale with a strong rim). Import a baked body like `AnchorRock.fbx`: no
imported materials, the mesh used directly (Blender's ×100 node scale does not apply). Both materials are `DigitalLove/VFX/LitRim`, because the pulse and
the map fade paint `_RimIntensity` and `_BaseColor`; a URP/Lit or emissive body would lose the fade.
Scale the rock to the rendered size of the variant it replaces, not to the physics radius, so no job
looks different. A seeded share of grey planets (0.65, one in three) gives the field some variety;
the bodies always wear white, never the grey copy. On top, every field body is shaded up to 20%
darker by its seed (`NodeBody.shadeNoise` on `FieldPlanet.prefab`; zero on the sun and endpoints),
so a field has a spread of shades rather than two levels. Repaint `baseColor` after every variant pick,
or a pooled body keeps the last material's colour.

## Evidence

- Contracts: `PuzzleChapterThreeContracts.cs`; listing `Chapters/03.asset`.
- Field and look: `SpaceShapingSession.BuildField`, `LatticeWells`, `NodeBody`, `NodeBodyShape`,
  `FieldPlanetLook`; tests `FieldPlanetGreyTests`.
- Bake: `PuzzleBrokenBodyChoice`, `PuzzleMultiShipSearch`, `FleetBodyPass`, `PuzzleMultiShipBake`,
  `PuzzleRepulsorCheck`, `PuzzleAnchorCheck`.
- Tests: `RepulsorFieldTests`, `PuzzleRepulsorCheckTests`, `PuzzleClearFleetTests`, `FleetFieldTests`,
  `ShippedJobs_MeetTheContract`.
