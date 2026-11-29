namespace DigitalLove.Game.SpaceShaping.Creator
{
    public readonly struct PuzzleFieldApplyResult
    {
        public readonly bool Success;
        public readonly PuzzleBakeStatus Status;
        public readonly PuzzleRunReport Report;

        public PuzzleFieldApplyResult(
            bool success, PuzzleBakeStatus status, PuzzleRunReport report)
        {
            Success = success;
            Status = status;
            Report = report;
        }
    }
}
