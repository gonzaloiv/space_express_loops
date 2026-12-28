namespace DigitalLove.Game.GesturePrompts
{
    // Which of the three pinch prompts shows while the player shapes: Pinch, Hold while the path
    // misses, and Let go once it arrives. A step changes only after its condition has held for
    // HoldSecs, so the words do not flicker at the edge of the window.
    public sealed class PinchSteps
    {
        public enum Step
        {
            Pinch,
            Hold,
            LetGo,
            Closed,
        }

        public const float HoldSecs = 0.15f;

        private Step step = Step.Pinch;
        private Step candidate = Step.Pinch;
        private float candidateSince;

        public Step Current => step;

        // pathArrives is null when no pinch is being shaped; otherwise whether the live path arrives.
        public Step Update(bool? pathArrives, float now)
        {
            if (step == Step.Closed)
                return step;

            Step want = Wanted(pathArrives);
            if (want == step)
            {
                candidate = step;
                return step;
            }

            if (want != candidate)
            {
                candidate = want;
                candidateSince = now;
            }
            else if (now - candidateSince >= HoldSecs)
            {
                step = want;
            }

            return step;
        }

        public void Reset()
        {
            step = Step.Pinch;
            candidate = Step.Pinch;
        }

        // Released while the path arrives closes the prompt; released early goes back to Pinch.
        private Step Wanted(bool? pathArrives)
        {
            if (pathArrives.HasValue)
                return pathArrives.Value ? Step.LetGo : Step.Hold;

            return step == Step.LetGo ? Step.Closed : Step.Pinch;
        }
    }
}
