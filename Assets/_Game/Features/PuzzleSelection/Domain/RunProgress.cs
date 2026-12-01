using System;

namespace DigitalLove.Game.PuzzleSelection
{
    public readonly struct RunProgress
    {
        private readonly bool[] solved;
        private readonly int[] stars;
        private readonly int[] late;
        private readonly bool[] opened;

        public int CurrentIndex { get; }
        public int Count { get; }
        public int HighestOpenedIndex { get; }

        private RunProgress(
            int currentIndex, int count, bool[] solved, RunTallies tallies, int highestOpened,
            bool[] openedFlags = null)
        {
            CurrentIndex = Clamp(currentIndex, count);
            Count = Math.Max(count, 0);
            opened = openedFlags != null ? CopyFlags(openedFlags, Count) : null;
            HighestOpenedIndex = opened != null ? LastSet(opened) : Math.Min(highestOpened, Count - 1);
            this.solved = CopyFlags(solved, Count);
            stars = CopyInts(tallies.Stars, Count);
            late = CopyInts(tallies.Late, Count);
        }

        public bool IsSolved(int index) => IsInRange(index) && solved[index];

        // The run opens a prefix; a composed map passes one flag per job, since the board opens apart
        // from the story.
        public bool IsOpened(int index) =>
            opened != null
                ? IsInRange(index) && opened[index]
                : index >= 0 && index <= HighestOpenedIndex;

        public bool IsOpenedUnsolved(int index) => IsOpened(index) && !IsSolved(index);

        public int Stars(int index) => IsInRange(index) ? stars[index] : 0;

        public int Late(int index) => IsInRange(index) ? late[index] : 0;

        public int SolvedCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < solved.Length; i++)
                {
                    if (solved[i])
                        count++;
                }

                return count;
            }
        }

        public bool IsFresh
        {
            get
            {
                for (int i = 0; i < solved.Length; i++)
                {
                    if (solved[i])
                        return false;
                }

                return CurrentIndex <= 0;
            }
        }

        public bool IsComplete
        {
            get
            {
                if (solved.Length == 0)
                    return false;

                for (int i = 0; i < solved.Length; i++)
                {
                    if (!solved[i])
                        return false;
                }

                return true;
            }
        }

        public static RunProgress FromSolved(
            int count, int currentIndex, bool[] solvedFlags, int[] starValues = null,
            int highestOpened = -1) =>
            FromTallies(
                count, currentIndex, solvedFlags, RunTallies.StarsOnly(starValues), highestOpened);

        public static RunProgress FromTallies(
            int count, int currentIndex, bool[] solvedFlags, RunTallies tallies,
            int highestOpened = -1) =>
            new(currentIndex, count, solvedFlags, tallies, highestOpened);

        public static RunProgress FromOpened(
            int count, int currentIndex, bool[] solvedFlags, RunTallies tallies, bool[] openedFlags) =>
            new(currentIndex, count, solvedFlags, tallies, -1, openedFlags ?? Array.Empty<bool>());

        private bool IsInRange(int index) => index >= 0 && index < solved.Length;

        private static int Clamp(int index, int count)
        {
            if (count <= 0)
                return 0;

            return Math.Min(Math.Max(index, 0), count - 1);
        }

        private static int LastSet(bool[] flags)
        {
            for (int i = flags.Length - 1; i >= 0; i--)
            {
                if (flags[i])
                    return i;
            }

            return -1;
        }

        private static bool[] CopyFlags(bool[] source, int count)
        {
            bool[] result = new bool[count];
            if (source == null)
                return result;

            int length = Math.Min(source.Length, count);
            for (int i = 0; i < length; i++)
                result[i] = source[i];

            return result;
        }

        private static int[] CopyInts(int[] source, int count)
        {
            int[] result = new int[count];
            if (source == null)
                return result;

            int length = Math.Min(source.Length, count);
            for (int i = 0; i < length; i++)
                result[i] = source[i];

            return result;
        }
    }
}
