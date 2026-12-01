using System;

namespace DigitalLove.Game.SpaceShaping
{
    // A delivered contract with no lines of its own signs off with a shared line. The job's slot
    // picks it, so a job always says the same line and consecutive slots differ.
    public static class FreelanceSignOff
    {
        private const int PoolSize = 6;

        public static string KeyFor(int ordinal)
        {
            int slot = ((Math.Max(1, ordinal) - 1) % PoolSize) + 1;
            return $"freelance_complete_{slot:D2}";
        }
    }
}
