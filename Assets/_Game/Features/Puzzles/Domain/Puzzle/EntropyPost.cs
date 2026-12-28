using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    public enum StarHold
    {
        Held,
        AtRisk,
        Lost
    }

    // The entropy post's reading, as heights from its foot (0) to its top (1). What remains is
    // [0, PreviewFrom), the pinch's cost [PreviewFrom, RemainingTop), the last edit up to LastEditTop,
    // and what is spent above. Overshoot is how far the pinch or the last
    // launch goes below the foot. A star at a use limit holds while the top stays at or above its height.
    public readonly struct EntropyPost
    {
        // The overshoot, as a share of the budget, that shows half of the line below the foot.
        private const float HalfLineOvershoot = 0.25f;

        public readonly float PreviewFrom;
        public readonly float RemainingTop;
        public readonly float LastEditTop;
        public readonly float Overshoot;

        // Shares of the budget: committed, the pinch in flight, the last edit, what is past zero.
        public EntropyPost(float committed, float pending, float lastEdit, float overshoot)
        {
            RemainingTop = 1f - Mathf.Clamp01(committed);
            PreviewFrom = Mathf.Max(RemainingTop - Mathf.Max(pending, 0f), 0f);
            LastEditTop = Mathf.Min(RemainingTop + Mathf.Max(lastEdit, 0f), 1f);
            Overshoot = Mathf.Max(overshoot, 0f);
        }

        public bool Overflow => Overshoot > 0f;

        // How much of the line below the foot shows, 0 to 1: it is plain after a small overshoot and
        // never outgrows its limit, since a wide pinch can cost several budgets.
        public float BelowFoot => Overshoot / (Overshoot + HalfLineOvershoot);

        // Where a use limit sits on the post: spending past it drops the top below it.
        public static float HeightOf(float useLimit) => 1f - Mathf.Clamp01(useLimit);

        public StarHold Star(float useLimit)
        {
            if (useLimit >= 1f)
                return Overflow ? StarHold.AtRisk : StarHold.Held;

            float height = HeightOf(useLimit);
            if (RemainingTop < height)
                return StarHold.Lost;

            return PreviewFrom < height ? StarHold.AtRisk : StarHold.Held;
        }
    }
}
