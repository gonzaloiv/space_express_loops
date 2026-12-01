namespace DigitalLove.Game.PuzzleSelection
{
    // What a job's card and the chapter tally read: its stars, its late count, and whether it grades.
    public readonly struct JobTally
    {
        public readonly int Stars;
        public readonly int Late;
        public readonly bool NoGrade;

        public JobTally(int stars, int late, bool noGrade)
        {
            Stars = stars;
            Late = late;
            NoGrade = noGrade;
        }
    }
}
