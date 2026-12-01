# Broken bodies look — dark rock anchors, pale repulsors

**Status:** now · presentation · updated 2026-12-01 — anchors become a dark broken-rock mesh;
repulsors become a pale, rimmed planet and lose their ring; a share of plain planets turns grey for
variety. Look only: no rebake, no field or bake change.

**Related:** [plans board](../README.md) · [broken bodies](../../solutions/bake/broken-bodies.md) ·
[glossary](../../design/glossary.md) · [the cube](../../design/systems/cube.md) §Feedback ·
[field elements](../../ideas/element-pack.md) §Rules

## Goal

A player tells the three bodies apart at a glance and without colour: a **planet** is a round sphere,
coloured or mid-grey, an **anchor** is dark and broken (shape + darkness: dead, will not answer the Wrap), a
**repulsor** is round but pale and rim-lit (luminance: an inverted planet, negative mass). The ring
around repulsors goes.

## Decisions

- **The body changes, not the field.** No grey zone around anchors: pinching empty space near an anchor
  is still a real edit (it spends and warps, [broken bodies](../../solutions/bake/broken-bodies.md)),
  so a grey area would show the field wrong; and the lattice tint belongs to the zone warp.
- **Planets get some grey variation (2026-12-01), not a global darkening.** Darkening every planet
  touches all 40 jobs, the map and the sun's read. Instead, a share of the ordinary planets wears a grey
  (desaturated) copy of its variant, so a field is not all coloured spheres and the pale repulsor and
  dark rock stand out less as "the only odd ones". The grey sits **between** the two body cues: mid
  luminance, normal rim, round shape — never as dark as the rock nor as bright as the pale.
- **Anchors keep the physics radius, not its visible size.** The source's radius drives separation and
  the bake; the rock is scaled to the **variant it replaces** (the planet meshes render at ~0.84–0.88 of
  the body), so the anchor reads the same size as the planets around it and no job moves.
- **Materials are `DigitalLove/VFX/LitRim`, like the planets.** The pulse sets `_RimIntensity` and
  tints paint `_BaseColor`; a URP/Lit rock would silently lose both.
- **The rock is authored, not built at runtime.** Each anchor mesh is a child on the body prefab,
  shown in place of the planet variant ([AGENTS](../../../AGENTS.md#no-runtime-asset-or-hierarchy-creation)).
- **Two different channels.** Anchors change shape, repulsors change brightness; never both on one body
  type, so they cannot be confused.
- **Pale is near-white albedo plus a strong rim, one material for every variant.** Tint and fade only
  paint `_BaseColor`, so the rim is what keeps a repulsor lit through the map's grey; an emissive pale
  would ignore the fade entirely. Route colour is cleared on sources, so it cannot wash the pale out.
- **One shape helper.** `NodeBody` is at 240 of 250 lines: move variant/rock/pale selection into
  `NodeBodyShape` and delete `NodeBodyMarks` with the ring.

## The pack

`Assets/_Ignore/LowPolySpace/3dModel/LowPolySpace.FBX`: the broken planets are `Planet_4_2Ast`
(242 tris), `Planet_4_3Ast` (554) and `Planet_4_4Ast` (390), all centred, UV0 in 0–1 and untextured;
the round `Planet_4_1/2/3` meshes are the intact versions. `_Ignore` is not shipped. The three
FieldPlanet variants are meshes ~1.0–1.2 across at local scales 0.818/0.834/0.898, so the rock takes a
per-variant scale that matches the variant's rendered size.

## Units

### U1 — pick and import the anchor rock

- Preview the three `Planet_4_xAst` meshes beside a planet variant at the same rendered size; pick the
  one that reads as a broken planet, not a different object.
- Extract that one mesh (`Planet_4_3Ast`) into a one-mesh FBX at
  `Assets/_Game/Features/Puzzles/FieldContent/Models/Anchor/AnchorRock.fbx`, centred and normalised
  to unit diameter, Y up, no object rotation, UVs kept for an occlusion bake. Copying the pack's FBX
  would ship every mesh in it; never reference `_Ignore` from a game prefab. (The pack is FBX 6.1,
  which Blender cannot import: it went Unity mesh → OBJ → Blender → FBX.)
- Two `DigitalLove/VFX/LitRim` materials in the same folder: `Anchor Rock.mat` (dark stone, low rim;
  `Anchor Rock Albedo.png` and `Anchor Rock Normal.png` on the FBX's UVs, base colour 0.3, 512 on
  Android) and `Planet Pale.mat` (near-white, strong rim, no texture).
- Exit: the mesh and both materials are in the feature folder; a screenshot beside a planet is in the
  chat.

### U2 — anchors wear the rock

- Add the rock as an authored child under `Body`, one per variant, hidden by default, each at the scale
  that matches its variant's rendered size. Rocks are siblings of the planet variants, not children of
  them, so hiding a variant does not hide the rock.
- New `NodeBodyShape` owns the planet renderers, rocks, pale material and the cached own materials:
  it picks the variant by seed, shows the planet or the rock, applies pale/own material, and returns
  the active renderer. `NodeBody` keeps pulse, tint, route colour, marks and visibility, and asks the
  shape for the active renderer. No `GetComponent`.
- Delete `stoneMaterials` from `NodeBody`; delete `Planet 01–03 Stone.mat` and their `Stone.png`
  (only those materials read them).
- `BodyMaterial` stays as the read-only test surface; an anchored body returns the rock's material.
- Tests: an anchored spawn shows the rock and hides the planet; the next pooled spawn restores the
  planet. Rewrite `Spawn_TurnsAnAnchorToStoneAndBack`; keep the reset and endpoint tests.
- Exit: fast suite green; 03_01 and 03_05 show rock anchors in the editor.

### U3 — pale repulsors, no ring

- Delete the `PushMark` child from the prefab and the `pushMarks` / `pushColor` fields; delete
  `NodeBodyMarks.cs` and keep `look` in `NodeBody`. **Keep** the push ring's mesh and material assets:
  Origin, Destination, Interchange and Cube still reference them.
- `NodeBodyShape` swaps `Planet Pale.mat` onto a pushed body and its own material otherwise; a pushed
  spawn that reuses a variant restores the pale too.
- Replace `Spawn_EnablesTheAuthoredPushMark` with a test that a pushed spawn wears the pale material
  and the next spawn clears it.
- Exit: fast suite green; 03_03 and 03_04 show pale repulsors and no ring.

### U4 — grey planets

- One authored grey material per planet variant in `Models/Planet 0n/` (`Planet 0n Grey.mat`,
  `DigitalLove/VFX/LitRim`, a desaturated copy of the variant's texture, mid luminance, the variant's
  own rim). The texture carries the colour, so a `_BaseColor` tint cannot grey it; no runtime material.
- `NodeBodyShape` takes the grey list (same order as the planet renderers) and, for a plain body
  only, picks grey from the **variant seed** (about one in three; a const, tune on the headset), so a
  job always looks the same and the map preview matches the field. Anchored or pushed bodies ignore
  it: rock and pale win.
- Grey is a look, not a kind: route colour, tint and the map fade paint it like any planet. The
  sun and the endpoints (origin/destination) are not `FieldPlanet` bodies and stay as they are.
- Repaint after the variant/grey pick: `Init` must recompute `baseColor` from the active material and
  call `ApplyBaseColor` (the same fix as the review's reused-variant bug), or a pooled body keeps the
  previous material's colour.
- Tests: the same seed always picks the same grey/colour; a grey spawn followed by a coloured seed
  restores the own material and colour; an anchored or pushed body never wears grey.
- Exit: fast suite green; 01_01 and a chapter 3 job show a mix of coloured and grey planets in the
  editor, and no grey reads as a rock or a pale repulsor.

## Implementation review (2026-12-01)

U1–U4 are in code and wired, and both reviews' findings are fixed; nothing blocks the headset read.
The grey tests live in `FieldPlanetGreyTests` (the look tests were over 250 lines).

Verified fine: `Sun.prefab` overrides `greyMaterials` to empty, and `AssertNoBodies` spawns the sun at
a grey index (2) and checks it keeps its sun material; `IsGrey` is `(seed + seed / 3) % 3 == 2`
(2, 4, 6, … one of each variant per nine); `ReusedGreyRepaintsTheNewMaterialsColour` checks the painted
`_BaseColor` after grey (0.45; lowered from 0.72 because the greys read near-white beside the pale
repulsor) → own (1.0) on the same renderer, so it fails without the repaint;
`GreyEvery` sits at the top; the serialized lists are no longer null-checked (the per-renderer checks
stay, since the sun variant removes two planet children); rock and pale win over grey; the prefab
wires grey, rocks and pale; `NodeBodyShape` 127 lines, every method under 25.

### U5 — headset read

1. In the field, a first-time player can say which body is the anchor and which is the repulsor
   without being told, with grey planets in the same field.
2. The rock reads as a broken planet, not a ship or decor.
3. Anchors still read through the map's grey fade; repulsors stand out on the map too.
4. A grey planet reads as an ordinary planet, not as a dead or broken body; the share of grey feels
   like variety, not a dull field (tune the share).
5. A pooled body that was an anchor, a repulsor or grey looks right in the next job.
6. Frame rate holds on 03_06 (three ships, both bodies).
