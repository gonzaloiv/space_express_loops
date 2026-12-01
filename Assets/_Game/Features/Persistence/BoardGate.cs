using System.Collections.Generic;
using DigitalLove.Casual.Levels;
using DigitalLove.DataAccess;
using DigitalLove.Game.PuzzleSelection;
using DigitalLove.Game.SpaceShaping;

namespace DigitalLove.Game.Persistence
{
    // A freelance contract opens once the story has taught what it uses: the story chapter holding
    // the first story job that covers it is passed. A job covers a contract when it has at least its
    // ships and every trait the contract uses. A contract the story never covers stays shut.
    public static class BoardGate
    {
        public static bool[] Opened(LevelSelector selector, PlayerData playerData)
        {
            PuzzleData[] story = RunMap.ReadLevels(selector);
            List<PuzzleData> board = selector.GetPostStoryLevels<PuzzleData>();
            List<LevelCompleteCookie> cookies = playerData.GetLevelCompleteCookies();
            bool[] opened = new bool[board.Count];
            for (int i = 0; i < board.Count; i++)
                opened[i] = IsOpen(selector, story, board[i], cookies);

            return opened;
        }

        public static bool AnyOpen(bool[] opened)
        {
            for (int i = 0; i < opened.Length; i++)
            {
                if (opened[i])
                    return true;
            }

            return false;
        }

        private static bool IsOpen(
            LevelSelector selector, PuzzleData[] story, PuzzleData contract,
            List<LevelCompleteCookie> cookies)
        {
            string chapter = TeachingChapter(story, contract);
            return chapter != null && selector.IsChapterPassed(chapter, cookies);
        }

        private static string TeachingChapter(PuzzleData[] story, PuzzleData contract)
        {
            if (contract == null)
                return null;

            for (int i = 0; i < story.Length; i++)
            {
                PuzzleData level = story[i];
                if (level != null && !string.IsNullOrEmpty(level.id) && Covers(level, contract))
                    return LevelData.GetChapterId(level.id);
            }

            return null;
        }

        private static bool Covers(PuzzleData story, PuzzleData contract)
        {
            if (story.ShipCount < contract.ShipCount)
                return false;
            if (contract.HasAnchor && !story.HasAnchor)
                return false;
            if (contract.HasRepulsor && !story.HasRepulsor)
                return false;
            if (!contract.HasSun && story.HasSun)
                return false;

            return true;
        }
    }
}
