# Rounds — the test

**Status:** later · space shaping · updated 2027-01-02 — one ship, two legs, one field: find out whether
the stop in the middle makes a new puzzle.

**Related:** [plans board](../README.md) ·
[later chapters](../../ideas/later-chapters.md#chapter-4--rounds-from-chaos-to-equilibrium)

## Goal

Decide whether rounds are chapter 4. A ship flies A → B, lands, and relaunches B → C over the same
field, with no editing between legs. If the legs feel independent, this is only a fleet flown in turn,
and it goes to freelance instead.

## Units

### U1 — one hand-made field

- A `Chain` ship relation: each run starts where the previous one ends. Both legs are predicted and
  drawn together; the ship flies them in order, with a short stop at B.
- Solved only when every leg arrives. No bake support yet.
- Exit: fast tests cover the chain and the "every leg arrives" rule.

### U2 — three fields, on the headset

1. **The stop matters:** growing B catches leg 1 and bends leg 2 away.
2. **The loop:** A → B → A; once solved, the ship keeps flying the round.
3. **Chaos to equilibrium:** two ships with a round each, every leg broken, settled by one or two edits.

- Exit: the questions below are answered, and chapter 4 is decided.

## Headset questions

1. Is it clear that one ship flies both legs, and in which order?
2. Does field 1 feel like one puzzle or two?
3. Does field 3 settling feel better than a normal arrival?
4. Can you follow four routes at once?
