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
        // launchArrives is whether the last launched path arrives, read only once the hands let go.
        public Step Update(bool? pathArrives, bool launchArrives, float now)
        {
            if (step == Step.Closed)
                return step;

            Step want = Wanted(pathArrives, launchArrives);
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

        // The launched path decides the release, not the words on screen: they trail the path by HoldSecs.
        private static Step Wanted(bool? pathArrives, bool launchArrives)
        {
            if (pathArrives.HasValue)
                return pathArrives.Value ? Step.LetGo : Step.Hold;

            return launchArrives ? Step.Closed : Step.Pinch;
        }
    }
}
