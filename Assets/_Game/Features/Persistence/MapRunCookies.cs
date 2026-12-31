using System.Collections.Generic;
using DigitalLove.Casual.Levels;
using DigitalLove.DataAccess;
using DigitalLove.Game.PuzzleSelection;
using DigitalLove.Game.SpaceShaping;

namespace DigitalLove.Game.Persistence
{
    public static class MapRunCookies
    {
        private const string BoardBulletinSeenCookieId = "board_bulletin_seen";

        // The map is the story plus the board once a contract is open (BoardGate). The story keeps
        // the pulse until the ending; after it the pulse moves to the board and every later map
        // reserves the unmapped slot the ending revealed, so nothing jumps. openAll (debug) opens
        // every story and board job without touching the save.
        public static MapRun BuildMap(
            LevelSelector selector, PlayerData playerData, bool openAll = false)
        {
            PuzzleData[] story = RunMap.ReadLevels(selector);
            RunProgress storyProgress = RunProgressCookies.Build(selector, playerData);
            bool ended = RunProgressCookies.HasSeenEnding(playerData, storyProgress.Count);
            int future = ended ? UnmappedShare(story) : 0;
            bool[] boardOpened = BoardGate.Opened(selector, playerData);
            if (!openAll && !BoardGate.AnyOpen(boardOpened))
                return new MapRun(story, storyProgress, -1, future);

            List<PuzzleData> board = selector.GetPostStoryLevels<PuzzleData>();
            PuzzleData[] levels = CombineLevels(story, board);
            bool[] solved = new bool[levels.Length];
            int[] stars = new int[levels.Length];
            int[] late = new int[levels.Length];
            ReadSolves(playerData.GetLevelCompleteCookies(), levels, solved, stars);
            LateDeliveryCookies.Read(playerData, levels, late);
            bool[] opened = CombineOpened(storyProgress, boardOpened);
            int focus = ended ? BoardFocus(story.Length, solved, opened) : StoryFocus(storyProgress);
            if (openAll)
                System.Array.Fill(opened, true);
            RunProgress progress = RunProgress.FromOpened(
                levels.Length, focus, solved, new RunTallies(stars, late), opened);
            return new MapRun(levels, progress, focus, future);
        }

        // The unmapped system is the next chapter, so it takes an average story chapter's share of
        // the arc: the story's jobs over its chapters. It does not follow the board, which grows.
        private static int UnmappedShare(PuzzleData[] story)
        {
            int chapters = 0;
            string previous = null;
            for (int i = 0; i < story.Length; i++)
            {
                if (story[i] == null || string.IsNullOrEmpty(story[i].id))
                    continue;

                string chapter = LevelData.GetChapterId(story[i].id);
                if (chapter != previous)
                    chapters++;
                previous = chapter;
            }

            return chapters > 0 ? System.Math.Max(1, (story.Length + chapters / 2) / chapters) : 0;
        }

        // The board bulletin plays once per save, on the first map with an open contract.
        public static bool IsBoardBulletinDue(LevelSelector selector, PlayerData playerData) =>
            !playerData.HasCookie(BoardBulletinSeenCookieId)
            && BoardGate.AnyOpen(BoardGate.Opened(selector, playerData));

        public static void MarkBoardBulletinSeen(PlayerData playerData) =>
            playerData.AddCookie(new Cookie(BoardBulletinSeenCookieId));

        internal static void ReadSolves(
            List<LevelCompleteCookie> cookies, IReadOnlyList<LevelData> levels,
            bool[] solved, int[] stars)
        {
            for (int i = 0; i < levels.Count; i++)
            {
                LevelData level = levels[i];
                if (level == null || string.IsNullOrEmpty(level.id))
                    continue;

                LevelCompleteCookie cookie = cookies.GetByLevelId(level.id);
                if (cookie == null)
                    continue;

                solved[i] = true;
                stars[i] = cookie.Score;
            }
        }

        private static PuzzleData[] CombineLevels(PuzzleData[] story, List<PuzzleData> postStory)
        {
            PuzzleData[] levels = new PuzzleData[story.Length + postStory.Count];
            story.CopyTo(levels, 0);
            for (int i = 0; i < postStory.Count; i++)
                levels[story.Length + i] = postStory[i];
            return levels;
        }

        private static bool[] CombineOpened(RunProgress story, bool[] boardOpened)
        {
            bool[] opened = new bool[story.Count + boardOpened.Length];
            for (int i = 0; i < story.Count; i++)
                opened[i] = story.IsOpened(i) || i == story.CurrentIndex;
            boardOpened.CopyTo(opened, story.Count);
            return opened;
        }

        // The story's pulse as a story-only map places it: the highest open unsolved job, else the
        // last solved one.
        private static int StoryFocus(RunProgress story)
        {
            int highest = -1;
            int lastSolved = -1;
            for (int i = 0; i < story.Count; i++)
            {
                if (story.IsSolved(i))
                    lastSolved = i;
                else if (story.IsOpened(i) || i == story.CurrentIndex)
                    highest = i;
            }

            return highest >= 0 ? highest : lastSolved;
        }

        // The board's first open unsolved contract; the last solved board job when none is left.
        private static int BoardFocus(int storyCount, bool[] solved, bool[] opened)
        {
            int lastSolved = -1;
            for (int i = storyCount; i < solved.Length; i++)
            {
                if (opened[i] && !solved[i])
                    return i;
                if (solved[i])
                    lastSolved = i;
            }

            return lastSolved;
        }
    }
}
