namespace DigitalLove.Game.PuzzleSelection
{
    // The per-job star and late counts carried together, so a progress build takes one argument.
    public readonly struct RunTallies
    {
        public readonly int[] Stars;
        public readonly int[] Late;

        public RunTallies(int[] stars, int[] late)
        {
            Stars = stars;
            Late = late;
        }

        public static RunTallies StarsOnly(int[] stars) => new(stars, null);
    }
}
