using NUnit.Framework;
using UnityEditor;

namespace DigitalLove.Game.SpaceShaping.Tests.EditMode
{
    public class PuzzleContractCardTests
    {
        private const string Chapters = "Assets/_Game/Resources/Chapters";

        [Test]
        public void ShowsContract_HidesOnlyTheTutorial()
        {
            Assert.IsFalse(Job("01/Job_01_01_Puzzle").ShowsContract);
            Assert.IsTrue(Job("90/Job_90_01_Puzzle").ShowsContract);
            Assert.IsTrue(Job("02/Job_02_01_Puzzle").ShowsContract);
        }

        private static PuzzleData Job(string relativePath)
        {
            PuzzleData puzzle = AssetDatabase.LoadAssetAtPath<PuzzleData>($"{Chapters}/{relativePath}.asset");
            Assert.IsNotNull(puzzle, relativePath);
            return puzzle;
        }
    }
}
