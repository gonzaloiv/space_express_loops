# Star reactions — Jim hears the grade

**Status:** idea · narrative · updated 2026-12-01 — left open when the script pass closed: decide
after the headset run whether Jim reacts to the stars.

**Related:** [story arc](../solutions/narrative/story-arc.md) · [core loop](../design/core-loop.md) §3

**The idea.** A 1★ and a 3★ job read the same today, though the eco rating is the mechanic. Play one
line from a shared three-line pool after the job's own complete line, **the first time** the player
earns each band (the `HeardJobLines` pattern the fail line uses), never every job: three lines over 19
graded jobs wear out fast. Skip jobs with no stars. Stars are entropy left, so 3★ is praise:

- 3★: *"Hardly touched the margin. The ledger is suspicious."*
- 2★: *"It landed. It cost what it cost."*
- 1★: *"That cost more than it paid. Do not do the math."*

**Cost.** Three `Global_en` keys and clips, and a hook in `PuzzleCompleteState.Speak` after the job's
complete line, with a test for the first-time rule.

**Why not now.** The script pass gave Jim a want and cut the spoken thesis; whether the grade also
needs his voice is a headset call, not a writing one.
