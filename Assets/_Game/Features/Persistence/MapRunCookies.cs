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

        public static MapRun BuildMap(LevelSelector selector, PlayerData playerData)
        {
            PuzzleData[] story = RunMap.ReadLevels(selector);
            RunProgress storyProgress = RunProgressCookies.Build(selector, playerData);
            List<PuzzleData> postStory = selector.GetPostStoryLevels<PuzzleData>();
            if (!RunProgressCookies.HasSeenEnding(playerData, storyProgress.Count)
                || postStory.Count == 0)
                return new MapRun(story, storyProgress, -1);

            PuzzleData[] levels = CombineLevels(story, postStory);
            bool[] solved = new bool[levels.Length];
            int[] stars = new int[levels.Length];
            int[] late = new int[levels.Length];
            List<LevelCompleteCookie> cookies = playerData.GetLevelCompleteCookies();
            ReadSolves(cookies, levels, solved, stars);
            LateDeliveryCookies.Read(playerData, levels, late);
            int focus = FocusIndex(story.Length, solved);
            RunProgress progress = RunProgress.FromTallies(
                levels.Length, focus, solved, new RunTallies(stars, late),
                highestOpened: levels.Length - 1);
            return new MapRun(levels, progress, focus);
        }

        // The board bulletin plays once per save, on the first map after the ending, when the
        // post-story chapter has at least one listed job.
        public static bool IsBoardBulletinDue(LevelSelector selector, PlayerData playerData)
        {
            RunProgress story = RunProgressCookies.Build(selector, playerData);
            if (!RunProgressCookies.HasSeenEnding(playerData, story.Count))
                return false;

            if (selector.GetPostStoryLevels<PuzzleData>().Count == 0)
                return false;

            return !playerData.HasCookie(BoardBulletinSeenCookieId);
        }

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

        private static int FocusIndex(int storyCount, bool[] solved)
        {
            for (int i = storyCount; i < solved.Length; i++)
            {
                if (!solved[i])
                    return i;
            }

            return solved.Length - 1;
        }
    }
}
