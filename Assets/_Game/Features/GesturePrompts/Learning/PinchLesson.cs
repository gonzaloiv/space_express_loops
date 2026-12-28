namespace DigitalLove.Game.GesturePrompts
{
    // What a committed pinch does to the prompts of one run: it closes the ones the player cannot act
    // on at once, and the first one that costs something queues Spend, which waits for its place.
    // Closing is not learning: an unlearned prompt returns in the next job.
    public sealed class PinchLesson
    {
        private bool spendQueued;
        private bool spendPending;

        // Spend was up in this run, so the run's end may mark it learned.
        public bool SpendShown { get; private set; }

        public static bool ClosesOnPinch(GestureKind kind) =>
            kind == GestureKind.Exit || kind == GestureKind.Stars || kind == GestureKind.Spend;

        // The prompts that hold Spend back: Scale teaches the pinch, Stars has Spend's place.
        public static bool HoldsSpend(GestureKind kind) =>
            kind == GestureKind.Scale || kind == GestureKind.Stars;

        public void PinchCommitted(bool canFail)
        {
            if (!canFail || spendQueued)
                return;

            spendQueued = true;
            spendPending = true;
        }

        // True once, when Spend is due and nothing holds it back.
        public bool TakeSpend(bool held)
        {
            if (!spendPending || held)
                return false;

            spendPending = false;
            return true;
        }

        public void MarkSpendShown() => SpendShown = true;

        public void Reset()
        {
            spendQueued = false;
            spendPending = false;
            SpendShown = false;
        }
    }
}
