# Puzzle Creator

Bakes the game's jobs. There are two ways in:

- **Shipped jobs** come from a contract (`Puzzle*Contracts.cs`) and are scanned and baked **off the
  editor** with `docs/tools/bake.ps1`. The steps are in the root `AGENTS.md`, "Bakes run off the editor".
- **Experiments** use the window below. It never touches the shipped jobs.

## The window

**DigitalLove/Space Shaping/Puzzle Creator**

| Field / button | What it is |
|---|---|
| **Seed asset** | The working brief. Every button reads or writes it; edit the asset to change the brief. |
| **Settings** | `SpaceShapingSettings`: the sim constants (scales, entropy, spacing). |
| **Shape** / **Planets** | Outputs of the two exports; you can also assign an authored pair. |
| **Export shape** / **Export planets** | The layout from the seed, then the planet positions from the shape. |
| **Generate (rebuild)** | Both exports, then a bake of the seed's brief. |
| **Find working seed** | Scans from the current seed until one bakes. Fleets search in the background, fewer seeds per press, and can be cancelled. |
| **Save level** | Saves the level under the seed's name, **over** any level already saved for that seed. |

## The brief

Every field has a tooltip on the `PuzzleSeed` asset. The ones that decide whether a bake passes:

| Field | Meaning |
|---|---|
| `seed` | Only decides the planet layout. |
| `planetCount` | The most important knob for fleets: use 9 or more. |
| `translatable` | The cube can be moved. Off means fixed cubes, for one ship or a fleet. |
| `zones` | Zones the solution scales (1–3). Fleets and repulsor jobs bake at **one** zone. |
| `mechanism` | The role the answer must have: `Any`, `Curve`, `Clear`, or `Mixed` (one ship, two zones or more). |
| `ships` / `relation` | Two or more ships make a fleet: `FanOut`, `Converge` or `Separate`. Set the relation; `Separate` is the default. |
| `anchors` / `pushes` | Broken bodies: planets fused on the ship's line, and repulsors beside it ([broken bodies](../../../../docs/solutions/bake/broken-bodies.md)). |
| `hasSun`, `sunPlacement`, `sunRule` | No sun needs `sunRule = Any`. Fleets need `OffCorridor`: a centred sun is always part of their answer. |

## When a bake is rejected

A rejection is a normal result, not a crash; the status says why.

- **`NoSolution`:** no zone solved it across a wide enough scale. Try another seed, or more planets.
- **`PushesNeedOneZone`:** a repulsor brief asked for more than one zone.
- **A single-ship job** needs a start that fails, and a movable one-zone job needs two routes.
- **Body briefs pass few seeds**, repulsors fewest of all. Scan more seeds before changing the brief.
