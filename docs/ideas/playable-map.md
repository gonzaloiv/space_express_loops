# Playable map — idea

**Status:** idea · presentation · flow · updated 2027-01-02 — the map becomes the place you play: the
selected node turns into the play field in place, and puzzles near solved ones open up, so moving the
cube around the map is exploring.

**Related:** [the cube](../design/systems/cube.md) (§The map uses the same cube) ·
[jobs](../design/jobs.md) · [progression](../design/systems/progression.md) ·
[vision](../design/vision.md) §3

## The idea

Two halves that want each other:

- **Play in place.** The selected map node scales up and becomes the play field: no second object, no
  pose jump, the vision's one view with no transition. It is the map's "scale the space" moment.
- **Explore around it.** Instead of a single "next" job, puzzles near a solved one are playable, so
  moving the cube reveals places the player can go, not only a view. Once play happens on the map,
  the neighbours are right there.

Either half can ship alone; play in place comes first, because exploring a map you leave to play is
weaker.

## The tension: the lessons are ordered

The 21 story jobs are a curriculum across three chapters ([jobs](../design/jobs.md),
[chapters](../design/chapters.md)). If anything nearby is playable, a player can reach the fleet or the
broken bodies before the move.

**Likely shape — a spine plus side puzzles.**

- The story jobs stay an ordered spine through the galaxy. Optional side puzzles sit near spine nodes
  and open once a neighbour is solved; each uses only lessons the spine has already taught.
- **The side puzzles may already exist.** The freelance contracts
  ([freelance board](../solutions/flow/freelance-board.md)) already open during the story, each once its
  lesson is taught, but sit on their own board; placing them beside the spine nodes that teach their lesson is the cheapest version. The map already shows a
  per-chapter tally (`map_chapter_tally`).
- **Moving becomes needed.** Finding side puzzles means moving the cube, so the map would teach the
  grab (a Move prompt, perhaps from the second map onwards). Today it does not, because the next job
  is preselected.

## What it would take

- **Play in place:** a play-only group on the node (or the existing play prefab posed to match it), a
  transition rig for the scale-up, and a soft-reset on return.
- **Explore:** a proximity unlock rule beside the spine's order (where the map applies progress today),
  a Galaxy layout that places the freelance (or new side) puzzles near their spine node, and the Move
  prompt on the map.

## When promoted, decide

- The selected prototype carries the full play rig, or the existing play prefab is posed to match.
- Neighbours visible behind play or hidden; the map root must not scale the selected node.
- Start check: build the session on enter, or split `Prepare` / `Start` and share it.
- After a solve: soft-reset to preview, light the node, and move the selection to the next spine job —
  or, with exploring, leave it where it is and light the newly opened neighbours.

## Risks

Play-only group completeness, prefab cost at 72 fps with neighbours visible, the mutated field on
return, no transition rig exists yet (it is new work, not a reuse), and the unlock rule letting a player
skip a lesson.

## Why not now

1.0 ships the separate play field and the ordered run. This is a project for an
update, split into plans (play in place, then exploring), after real players have played the spine.
