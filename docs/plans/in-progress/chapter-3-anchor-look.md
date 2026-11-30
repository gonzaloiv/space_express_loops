# Chapter 3 — the anchor look

**Status:** now · presentation · updated 2026-11-30 — anchored planets turn to stone: the body wears a
grey stone version of its own variant. No extra geometry (the clamps were cut the same day). Group:
[anchors](chapter-3-anchors.md) · [chapter 3 jobs](chapter-3-jobs.md).

**Related:** [plans board](../README.md) · [the cube](../../design/systems/cube.md) §Feedback

## Goal

The anchor must read as **fixed, cannot change** without speaking the endpoints' language (rings,
route colours) and without extra geometry. A petrified planet does that (decided 2026-11-30).

## Decisions

- **Stone, not a mark.** The first ring read as an endpoint; the clamps (a baked mesh) were more
  geometry than the idea needs. A greyed body is the simplest "dead, can't change".
- **Not a colour.** Endpoint bodies are painted their route colour, so a coloured anchor would read as
  an endpoint. Grey carries no route.
- **One stone material per variant.** `Planet 0N Stone.mat` copies `Planet 0N.mat` with a desaturated,
  slightly contrasted albedo (`Planet 0N Stone.png`, generated once in the editor) and smoothness
  ≤ 0.2. The planets keep their variety; only the colour goes.
- **Swap the material, keep the renderer.** `NodeBody.stoneMaterials` lists the three in `renderers`
  order. An anchored look swaps the active renderer's `sharedMaterial`; any other look restores the
  variant's own (read once before any swap), so a pooled anchor comes back normal.
- **Tint and route colour still apply on top** (fades, state dim, the refusal pulse).
- **Risk:** the map's fade is a grey tint too. Check on the headset that a stone anchor still reads
  apart from a dimmed planet.

## Units

### U1 — the stone look (done 2026-11-30)

- `NodeBody`: `stoneMaterials`, `ApplyBodyMaterial`; `NodeBodyMarks` keeps only the push mark.
- `FieldPlanet.prefab`: the three stone materials wired; the `AnchorMark` child and
  `Meshes/AnchorClamps.asset` deleted.
- Test: `Spawn_TurnsAnAnchorToStoneAndBack`. `FieldPlanetLookTests` 5/5 and the fast
  `SpaceShaping.Tests.EditMode` 118/118 pass.

## Manual check (headset)

1. An anchored planet in 03_01 reads as stone, not as an endpoint and not as missing.
2. Each of the three planet variants has a stone version that reads as the same planet.
3. A stone anchor still reads apart from a faded or dimmed planet (map, state dim).
4. A pooled planet that was an anchor looks normal in the next job.
5. Tuning: if the stone is too dark or too flat from the seat, regenerate the PNGs with a different
   contrast/brightness (now contrast 1.2, brightness 0.55; darkened from 0.85 on 2026-11-30).
