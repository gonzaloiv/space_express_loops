# Collapsed body — into the jobs

**Status:** later · space shaping · updated 2027-01-02 — chapter 3 gets a third kind of damage, and two
freelance contracts reuse it. Waits for [the mechanic](collapsed-body-mechanic.md)'s go.

**Bakes:** off the editor — U2, U3.

**Related:** [plans board](../README.md) · [chapters](../../design/chapters.md) ·
[dark systems](../../solutions/bake/dark-systems.md)

## Goal

Chapter 3 shows three kinds of damage: one body will not move, one pulls too hard, one pushes. Jobs are
converted in place: ids, job count, ending and saves stay as they are.

| Job | Today | Becomes |
|---|---|---|
| 3-2 | anchor among decoys, sold star | **collapsed body** among big decoys, still no star: it is what was left |
| 3-5 | anchor + repulsor | **collapsed body + repulsor** |
| 3-6 | anchor + repulsor, three ships | unchanged; try adding a collapsed body, keep today's if few seeds pass |

## Units

### U1 — the look

- An authored collapsed body on `FieldPlanet.prefab`, chosen in `NodeBodyShape`, told apart by shape
  and keeping the map fade (`LitRim`).
- Exit: it reads in the field and on the map.

### U2 — 3-2 and 3-5

- Change both contracts, scan, bake, list. New Jim intros in text and voice: 3-2's says only one body is
  fused, 3-5's says one will not move. Clients and cargo stay. Check both manual entries.
- Exit: `ShippedJobs_MeetTheContract` green; [jobs](../../design/jobs.md) and
  [chapters](../../design/chapters.md) updated.

### U3 — freelance, and the 3-6 try

- Convert two of the twenty contracts, picked from the ones that play easy in the
  [freelance update](freelance-update.md) playtest. Teach `BoardGate` the new trait, so they open after
  chapter 3.
- Scan 3-6 with the extra body last; it is the slowest scan.
- Exit: both contracts stay shut until chapter 3 is passed; 3-6 is decided.

## Headset check

1. 3-2: the tiny body reads as the sold star's remains, and the big decoys mislead.
2. 3-5: the path threads pull and push without feeling random.
3. A save with chapter 3 solved keeps its stars, and nothing replays.
4. Both contracts open after chapter 3. The frame rate holds.
