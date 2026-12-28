using DigitalLove.Game.SpaceShaping;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator.Tests.EditMode
{
    public class PuzzleHalfTurnTests
    {
        private const string SettingsPath =
            "Assets/_Game/Features/PuzzleCreator/Data/SpaceShapingSettings.asset";
        private const string JobPath = "Assets/_Game/Resources/Chapters/01/Job_01_01_Puzzle.asset";

        [Test]
        public void TurnedJobAndAnswer_StillReplayAndTurnBack()
        {
            SpaceShapingSettings settings =
                AssetDatabase.LoadAssetAtPath<SpaceShapingSettings>(SettingsPath);
            Assert.IsNotNull(settings, SettingsPath);
            PuzzleData puzzle = Object.Instantiate(AssetDatabase.LoadAssetAtPath<PuzzleData>(JobPath));
            PuzzleAnswerAsset answer = Object.Instantiate(
                AssetDatabase.LoadAssetAtPath<PuzzleAnswerAsset>(PuzzleAnswerAsset.PathFor("01_01")));
            Assert.IsNotNull(puzzle, JobPath);
            Assert.IsNotNull(answer, "01_01 answer");
            try
            {
                CheckTurned(puzzle, answer, settings);
            }
            finally
            {
                Object.DestroyImmediate(puzzle);
                Object.DestroyImmediate(answer);
            }
        }

        private static void CheckTurned(
            PuzzleData puzzle, PuzzleAnswerAsset answer, SpaceShapingSettings settings)
        {
            Vector3 origin = puzzle.origin;
            Vector3 frame = puzzle.frames[0].centre;
            Vector3 home = puzzle.sources[1].home;
            Vector3 zone = answer.zones[0].centre;
            PuzzleHalfTurn.Apply(puzzle, answer.zones);

            Assert.AreEqual(new Vector3(-origin.x, origin.y, -origin.z), puzzle.origin);
            Assert.AreEqual(new Vector3(-frame.x, frame.y, -frame.z), puzzle.frames[0].centre);
            Assert.AreEqual(new Vector3(-home.x, home.y, -home.z), puzzle.sources[1].home);
            Assert.AreEqual(new Vector3(-zone.x, zone.y, -zone.z), answer.zones[0].centre);
            Assert.IsTrue(
                PuzzleAnswerReplay.Lands(
                    puzzle, answer, PuzzleSimSettings.From(settings), out string problem),
                problem);

            PuzzleHalfTurn.Apply(puzzle, answer.zones);
            Assert.AreEqual(origin, puzzle.origin);
            Assert.AreEqual(frame, puzzle.frames[0].centre);
            Assert.AreEqual(home, puzzle.sources[1].home);
            Assert.AreEqual(zone, answer.zones[0].centre);
        }
    }
}
