using DigitalLove.Game.SpaceShaping;

namespace DigitalLove.Game.PuzzleSelection
{
    public readonly struct JobEntry
    {
        public readonly int Index;
        public readonly PuzzleData Puzzle;
        public readonly JobState State;
        public readonly JobTally Tally;

        public JobEntry(int index, PuzzleData puzzle, JobState state, JobTally tally)
        {
            Index = index;
            Puzzle = puzzle;
            State = state;
            Tally = tally;
        }

        public int Stars => Tally.Stars;

        public int Late => Tally.Late;

        public bool NoGrade => Tally.NoGrade;

        // Every graded job shows its stars: lit for what a solve earned, unlit while it is still to
        // complete or not reached yet. Only the ungraded tutorial shows none.
        public bool ShowsStars => !NoGrade;
    }
}
