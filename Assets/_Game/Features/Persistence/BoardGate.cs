using System.Collections.Generic;
using DigitalLove.Casual.Levels;
using DigitalLove.DataAccess;
using DigitalLove.Game.PuzzleSelection;
using DigitalLove.Game.SpaceShaping;

namespace DigitalLove.Game.Persistence
{
    // A freelance contract opens once the story has shown everything it uses: for each trait (its
    // ship count, an anchor, a repulsor, no sun) find the story's first job with it, and wait for
    // the latest of those jobs' chapters to be passed. Traits are checked apart, so a contract never
    // hangs on one story job keeping a mix. A trait the story never shows keeps it shut.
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

        // The chapter of the latest trait's first story job; null when the story never shows one.
        private static string TeachingChapter(PuzzleData[] story, PuzzleData contract)
        {
            if (contract == null)
                return null;

            int last = FirstShowing(story, contract, Trait.Ships);
            if (contract.HasAnchor)
                last = Latest(last, FirstShowing(story, contract, Trait.Anchor));
            if (contract.HasRepulsor)
                last = Latest(last, FirstShowing(story, contract, Trait.Repulsor));
            if (!contract.HasSun)
                last = Latest(last, FirstShowing(story, contract, Trait.Sunless));

            return last >= 0 ? LevelData.GetChapterId(story[last].id) : null;
        }

        private static int FirstShowing(PuzzleData[] story, PuzzleData contract, Trait trait)
        {
            for (int i = 0; i < story.Length; i++)
            {
                PuzzleData level = story[i];
                if (level != null && !string.IsNullOrEmpty(level.id) && Shows(level, contract, trait))
                    return i;
            }

            return -1;
        }

        private static bool Shows(PuzzleData level, PuzzleData contract, Trait trait)
        {
            if (trait == Trait.Ships)
                return level.ShipCount >= contract.ShipCount;
            if (trait == Trait.Anchor)
                return level.HasAnchor;
            if (trait == Trait.Repulsor)
                return level.HasRepulsor;

            return !level.HasSun;
        }

        // A missing trait (-1) keeps the contract shut.
        private static int Latest(int a, int b) => a < 0 || b < 0 ? -1 : (a > b ? a : b);

        private enum Trait
        {
            Ships,
            Anchor,
            Repulsor,
            Sunless,
        }
    }
}
