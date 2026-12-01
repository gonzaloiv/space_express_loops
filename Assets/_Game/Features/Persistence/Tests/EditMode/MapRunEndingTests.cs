using DigitalLove.Casual.Levels;
using DigitalLove.DataAccess;
using DigitalLove.Game.PuzzleSelection;
using DigitalLove.Game.SpaceShaping;
using NUnit.Framework;

namespace DigitalLove.Game.Persistence.Tests
{
    // The ending's map and every map after it: the unmapped slot, its share, the story's stars.
    public class MapRunEndingTests
    {
        private readonly ProgressFixtures fixtures = new();

        [TearDown]
        public void TearDown() => fixtures.DestroyAll();

        [Test]
        public void BuildMapRun_PlacesTheFutureSlotAfterTheBoard()
        {
            LevelSelector selector = Selector(Board("90_01", "90_02"));
            MapRun run = MapRunCookies.BuildMap(selector, StoryComplete());

            PuzzleMap map = RunMap.Build(run);

            Assert.AreEqual(2, map.Chapters.Count);
            Assert.AreEqual(2, map.PulseIndex);
            Assert.IsTrue(map.Future.Has);
            Assert.Greater(
                map.Future.Centre.x, map.Chapters[map.Chapters.Count - 1].Centre.x);
        }

        [Test]
        public void BuildMapRun_MatchesTheNextMapsSystems()
        {
            LevelSelector selector = Selector(Board("90_01", "90_02"));
            PuzzleMap ending = RunMap.Build(MapRunCookies.BuildMap(selector, StoryComplete()));
            PuzzleMap next = RunMap.Build(MapRunCookies.BuildMap(selector, StoryComplete()));

            Assert.AreEqual(next.Chapters.Count, ending.Chapters.Count);
            for (int i = 0; i < ending.Chapters.Count; i++)
            {
                Assert.AreEqual(next.Chapters[i].Centre, ending.Chapters[i].Centre);
                Assert.AreEqual(next.Chapters[i].Radius, ending.Chapters[i].Radius);
            }

            Assert.AreEqual(next.Future.Centre, ending.Future.Centre);
            Assert.AreEqual(next.Future.Radius, ending.Future.Radius);
            for (int i = 0; i < ending.Count; i++)
                Assert.AreEqual(next.Position(i), ending.Position(i));
        }

        // The unmapped slot is an average story chapter, so the update's bigger board does not
        // double it.
        [Test]
        public void FutureSize_IsAStoryChapterAndIgnoresTheBoardSize()
        {
            MapRun small = MapRunCookies.BuildMap(Selector(Board("90_01", "90_02")), StoryComplete());
            MapRun big = MapRunCookies.BuildMap(
                Selector(Board("90_01", "90_02", "90_03", "90_04", "90_05")), StoryComplete());

            Assert.AreEqual(2, small.FutureSize);
            Assert.AreEqual(2, big.FutureSize);
        }

        [Test]
        public void FutureSize_IsZeroBeforeTheEnding()
        {
            MapRun run = MapRunCookies.BuildMap(Selector(Board("90_01")), StorySolved());

            Assert.AreEqual(0, run.FutureSize);
        }

        // A board with no open contract still keeps the slot the ending revealed.
        [Test]
        public void FutureSize_IsKeptWithNoOpenContract()
        {
            LevelSelector selector = Selector(new[] { fixtures.Puzzle("90_01", ships: 3) });

            MapRun run = MapRunCookies.BuildMap(selector, StoryComplete());

            Assert.AreEqual(2, run.Levels.Count);
            Assert.AreEqual(2, run.FutureSize);
            Assert.IsTrue(RunMap.Build(run).Future.Has);
        }

        [Test]
        public void StoryMap_IgnoresBoardStars()
        {
            LevelSelector selector = Selector(Board("90_01", "90_02"));
            PlayerData playerData = StoryComplete();
            RunProgressCookies.RecordSolve(playerData, "90_02", 3);

            PuzzleMap storyMap = RunMap.Build(
                selector, RunProgressCookies.Build(selector, playerData));
            PuzzleMap composed = RunMap.Build(MapRunCookies.BuildMap(selector, playerData));

            Assert.AreEqual(2, storyMap.TotalStars);
            Assert.AreEqual(5, composed.TotalStars);
        }

        private PlayerData StorySolved()
        {
            PlayerData playerData = new();
            fixtures.AddComplete(playerData, "01_01", 1);
            fixtures.AddComplete(playerData, "01_02", 1);
            return playerData;
        }

        private PlayerData StoryComplete()
        {
            PlayerData playerData = StorySolved();
            RunProgressCookies.MarkEndingSeen(playerData, 2);
            return playerData;
        }

        private PuzzleData[] Board(params string[] ids)
        {
            PuzzleData[] board = new PuzzleData[ids.Length];
            for (int i = 0; i < ids.Length; i++)
                board[i] = fixtures.Puzzle(ids[i]);
            return board;
        }

        private LevelSelector Selector(PuzzleData[] board) =>
            fixtures.SelectorWithPostStory(
                new[] { fixtures.Puzzle("01_01"), fixtures.Puzzle("01_02") }, board);
    }
}
