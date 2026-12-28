using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    // How hard the budget weighs on the room, the pinch in flight included. Drain grows from the first
    // spend and is full at zero; Danger starts below zero and is full a little past it. A job that
    // cannot fail has neither.
    public readonly struct EntropyStrain
    {
        // How far past the budget, as a share of it, the danger takes to reach full.
        public const float DangerRange = 0.15f;

        public readonly float Drain;
        public readonly float Danger;

        private EntropyStrain(float use)
        {
            Drain = Mathf.Clamp01(use);
            Danger = Mathf.Clamp01((use - 1f) / DangerRange);
        }

        public static EntropyStrain From(PuzzleReadout readout) => new(readout.BudgetUse);
    }
}
