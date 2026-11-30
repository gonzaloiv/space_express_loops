# Freelance — the board opens

**Status:** now · flow · updated 2026-11-30 — U1 and U2 in: the due check, the bulletin and both keys
are on the local `Levels` table; the two keys still need pushing to the remote sheet before the next
sync. The first map after the ending types a short console bulletin announcing the freelance board,
once per save. No new view.

**Related:** [plans board](../README.md) · [launch](freelance-launch.md) ·
[track](freelance-track.md)

## Goal

After the ending, the player knows there is more to play: the console says the board is open, then
the map comes back with the freelance system and the pulse on `90_01`.

## Decisions

- **Reuse the bulletin path.** `PuzzleSelectionState.TryPlayBulletin` already types lines on the
  `ConsoleScreen` before the map, once per chapter. The board bulletin is a second, separate check
  in the same place, played before the map; no new view or prefab.
- **Due when:** the ending is seen (`RunProgressCookies.HasSeenEnding`), `postStoryChapters` has at
  least one listed level, and the `board_bulletin_seen` cookie is absent. Mark it seen when it plays.
  A save that saw the ending in an earlier build still gets it once.
- **Not `chapter_90_bulletin`.** A chapter bulletin fires after the chapter's first *solve*; this one
  fires before the first freelance job. Its own keys keep the two apart.
- **The logic lives in `MapRunCookies`** (it already owns the post-story read, 70 lines), not in
  `RunProgressCookies` (187 lines, flagged for a split in the track review).
- **No Jim, no clip.** Console text only, like the bulletins; the ending stays the story's.
- **Lines** (Levels table, typed in key order), in the wire's voice and the safe-limit theme:
  - `freelance_board_bulletin_01` = "> NEW BOARD: OPEN CONTRACTS."
  - `freelance_board_bulletin_02` = "> NEW JOBS. NO BRIEFING. SAME SAFE LIMIT."

## Units

### U1 — the due check and the bulletin (done 2026-11-30)

- `MapRunCookies.IsBoardBulletinDue(selector, playerData)` and `MarkBoardBulletinSeen(playerData)`.
- `PuzzleSelectionState.Enter`: after `TryPlayBulletin` returns false, try the board bulletin, then
  `ShowMap`. Keep `Enter` under 25 lines (fold both into one `TryPlayConsole` if needed).
- Tests (Persistence, fast): not due before the ending; due after it with a listed post-story level;
  not due with an empty `postStoryChapters`; not due once marked.
- Exit: the fast and Persistence suites are green.

- **Review (2026-11-30):** matches the plan. Nit: "TEN JOBS" goes stale with the first update (20
  contracts); a save that first sees the ending after it reads ten. Reword to "> NEW JOBS. NO
  BRIEFING. SAME SAFE LIMIT." now, or change the line in [freelance update](../backlog/freelance-update.md)
  U1.

  Applied (2026-11-30): line 02 now reads "> NEW JOBS. NO BRIEFING. SAME SAFE LIMIT."; mirror the
  change to the remote sheet with the other two keys.

### U2 — the keys (done 2026-11-30, pushed locally; mirror to the sheet before the next sync)

- Add the two keys to the **remote sheet first**, then pull, and check they survived.
- Extend `PuzzleFreelanceKeyTests` (or a sibling) to assert both keys exist in `Levels_en`.
- Exit: the key test is green after a pull.

## Manual check (headset)

1. Before the ending, no board bulletin on any map return.
2. Solve the story's last job: the ending plays, then the console types the two board lines, then
   the map returns with the freelance system and the pulse on `90_01`.
3. Leave and come back to the map: no bulletin.
4. Restart the app: no bulletin; the board is still open.
5. Coverage and the wire still read the story's count.
