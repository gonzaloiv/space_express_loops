using System.Collections.Generic;
using DigitalLove.Casual.Levels;
using DigitalLove.Game.SpaceShaping;

namespace DigitalLove.Game.PuzzleSelection
{
    public static class RunMap
    {
        public static PuzzleData[] ReadLevels(LevelSelector selector)
        {
            int count = selector.TotalLevelsCount;
            PuzzleData[] levels = new PuzzleData[count];
            for (int i = 0; i < count; i++)
                levels[i] = selector.GetLevelByGlobalIndex<PuzzleData>(i);

            return levels;
        }

        public static PuzzleMap Build(LevelSelector selector, RunProgress progress) =>
            Build(ReadLevels(selector), progress);

        // Each chapter is its own system on the map, so an episode reads as a place.
        public static PuzzleMap Build(
            IReadOnlyList<PuzzleData> levels, RunProgress progress, int focusIndex = -1) =>
            Build(levels, progress, focusIndex, 0);

        // The ending's map reserves the next chapter's share on the arc, so the story systems sit
        // exactly where the next map puts them and the dim slot becomes that chapter. No job is added.
        public static PuzzleMap BuildEnding(
            IReadOnlyList<PuzzleData> levels, RunProgress progress, int futureSize,
            int focusIndex = -1) =>
            Build(levels, progress, focusIndex, futureSize);

        private static PuzzleMap Build(
            IReadOnlyList<PuzzleData> levels, RunProgress progress, int focusIndex, int futureSize)
        {
            List<string> ids = new();
            List<int> sizes = new();
            GroupChapters(levels, ids, sizes);

            List<int> layoutSizes = new(sizes);
            if (futureSize > 0)
                layoutSizes.Add(futureSize);
            PuzzleMapLayout layout = PuzzleMapLayout.Systems(layoutSizes);

            MapChapter[] chapters = new MapChapter[ids.Count];
            int start = 0;
            for (int i = 0; i < ids.Count; i++)
            {
                chapters[i] = new MapChapter(ids[i], start, sizes[i], layout.Centre(i), layout.Radius(i));
                start += sizes[i];
            }

            FutureSystem future = futureSize > 0
                ? new FutureSystem(layout.Centre(ids.Count), layout.Radius(ids.Count))
                : default;
            return PuzzleMap.FromLevels(
                levels, progress, layout, chapters, focusIndex, future);
        }

        // Consecutive jobs with the same chapter id ("02" of "02_03") form one group.
        private static void GroupChapters(
            IReadOnlyList<PuzzleData> levels, List<string> ids, List<int> sizes)
        {
            for (int i = 0; i < levels.Count; i++)
            {
                string id = ChapterOf(levels[i]);
                if (ids.Count > 0 && ids[ids.Count - 1] == id)
                {
                    sizes[sizes.Count - 1]++;
                    continue;
                }

                ids.Add(id);
                sizes.Add(1);
            }
        }

        private static string ChapterOf(PuzzleData level) =>
            level == null || string.IsNullOrEmpty(level.id) ? string.Empty : LevelData.GetChapterId(level.id);
    }
}
