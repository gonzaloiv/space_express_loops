using System.Collections.Generic;
using DigitalLove.Game.SpaceShaping;
using UnityEngine;

namespace DigitalLove.Game.PuzzleSelection
{
    public class PuzzleMap
    {
        private readonly JobEntry[] entries;
        private readonly Vector3[] positions;
        private readonly MapChapter[] chapters;
        private readonly FutureSystem future;
        private readonly int focusIndex;
        private int selectedIndex;

        private PuzzleMap(
            JobEntry[] entries, Vector3[] positions, MapChapter[] chapters, int selectedIndex,
            int focusIndex, FutureSystem future)
        {
            this.entries = entries;
            this.positions = positions;
            this.chapters = chapters ?? System.Array.Empty<MapChapter>();
            this.future = future;
            this.focusIndex = focusIndex >= 0 && focusIndex < entries.Length ? focusIndex : -1;
            this.selectedIndex = entries.Length > 0
                ? Mathf.Clamp(selectedIndex, 0, entries.Length - 1)
                : -1;
        }

        public int Count => entries.Length;

        public IReadOnlyList<MapChapter> Chapters => chapters;

        // The next chapter's preview slot; absent on a normal map.
        public FutureSystem Future => future;

        // The route's hop between two systems: the job that opens a new chapter.
        public bool StartsChapter(int index)
        {
            for (int i = 0; i < chapters.Length; i++)
            {
                if (chapters[i].StartsAt(index))
                    return true;
            }

            return false;
        }

        public int SelectedIndex => selectedIndex;

        public int HighestCurrentIndex
        {
            get
            {
                int highest = -1;
                int lastSolved = -1;
                for (int i = 0; i < entries.Length; i++)
                {
                    if (entries[i].State == JobState.Current)
                        highest = i;
                    else if (entries[i].State == JobState.Solved)
                        lastSolved = i;
                }

                return highest >= 0 ? highest : lastSolved;
            }
        }

        public int PulseIndex => focusIndex >= 0 ? focusIndex : HighestCurrentIndex;

        public int TotalStars => SumStars(0, entries.Length);

        public int MaxStars => GradedCount(0, entries.Length) * PuzzleGrade.MaxStars;

        public int SolvedIn(MapChapter chapter)
        {
            int solved = 0;
            for (int i = First(chapter); i < End(chapter); i++)
            {
                if (entries[i].State == JobState.Solved)
                    solved++;
            }

            return solved;
        }

        public int StarsIn(MapChapter chapter) => SumStars(First(chapter), End(chapter));

        public int LateIn(MapChapter chapter) => SumLate(First(chapter), End(chapter));

        public int MaxStarsIn(MapChapter chapter) =>
            GradedCount(First(chapter), End(chapter)) * PuzzleGrade.MaxStars;

        public JobEntry Selected => IsInRange(selectedIndex) ? entries[selectedIndex] : default;

        public PuzzleData SelectedPuzzle => Selected.Puzzle;

        public bool CanEnter =>
            IsInRange(selectedIndex)
            && Selected.State != JobState.Locked
            && Selected.Puzzle != null;

        public JobEntry this[int index] => IsInRange(index) ? entries[index] : default;

        public Vector3 Position(int index) => IsInRange(index) ? positions[index] : Vector3.zero;

        // The job nearest a point in map space. The held job keeps the pick until another is closer by
        // more than `stickiness` of the held job's distance, so the cube does not flicker between
        // close jobs.
        public int NearestTo(Vector3 point, int held = -1, float stickiness = 0f)
        {
            int nearest = -1;
            float nearestDistance = float.MaxValue;
            for (int i = 0; i < positions.Length; i++)
            {
                float distance = Vector3.Distance(positions[i], point);
                if (distance >= nearestDistance)
                    continue;

                nearestDistance = distance;
                nearest = i;
            }

            if (!IsInRange(held) || nearest == held)
                return nearest;

            float heldDistance = Vector3.Distance(positions[held], point);
            return nearestDistance < heldDistance * (1f - Mathf.Clamp01(stickiness)) ? nearest : held;
        }

        public bool Select(int index)
        {
            if (!IsInRange(index) || index == selectedIndex)
                return false;

            selectedIndex = index;
            return true;
        }

        // Selects the job carrying this puzzle; false when the map has no such job.
        public bool SelectPuzzle(PuzzleData puzzle)
        {
            for (int i = 0; i < entries.Length; i++)
            {
                if (puzzle != null && entries[i].Puzzle == puzzle)
                    return Select(i);
            }

            return false;
        }

        public bool SelectNext(int delta)
        {
            if (delta == 0 || entries.Length == 0)
                return false;

            int target = Mathf.Clamp(selectedIndex + delta, 0, entries.Length - 1);
            return Select(target);
        }

        public static PuzzleMap FromLevels(
            IReadOnlyList<PuzzleData> levels, RunProgress progress, PuzzleMapLayout layout,
            MapChapter[] chapters = null, int focusIndex = -1, FutureSystem future = default)
        {
            JobEntry[] entries = RunJobs.FromLevels(levels, progress);
            Vector3[] positions = new Vector3[entries.Length];
            for (int i = 0; i < entries.Length; i++)
                positions[i] = layout.At(i);

            return new PuzzleMap(
                entries, positions, chapters, progress.CurrentIndex, focusIndex, future);
        }

        private bool IsInRange(int index) => index >= 0 && index < entries.Length;

        private int First(MapChapter chapter) => Mathf.Clamp(chapter.Start, 0, entries.Length);

        private int End(MapChapter chapter) =>
            Mathf.Clamp(chapter.Start + chapter.Count, First(chapter), entries.Length);

        private int SumStars(int from, int to)
        {
            int total = 0;
            for (int i = from; i < to; i++)
            {
                if (!entries[i].NoGrade)
                    total += entries[i].Stars;
            }

            return total;
        }

        private int GradedCount(int from, int to)
        {
            int count = 0;
            for (int i = from; i < to; i++)
            {
                if (!entries[i].NoGrade)
                    count++;
            }

            return count;
        }

        // Every job that can fail counts, graded or not: job 2 has no stars but its budget can run out.
        private int SumLate(int from, int to)
        {
            int total = 0;
            for (int i = from; i < to; i++)
                total += entries[i].Late;

            return total;
        }
    }
}
