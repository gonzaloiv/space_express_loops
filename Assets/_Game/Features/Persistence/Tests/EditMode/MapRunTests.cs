using DigitalLove.Casual.Levels;
using DigitalLove.DataAccess;
using DigitalLove.Game.PuzzleSelection;
using DigitalLove.Game.SpaceShaping;
using NUnit.Framework;

namespace DigitalLove.Game.Persistence.Tests
{
    public class MapRunTests
    {
        private readonly ProgressFixtures fixtures = new();

        [TearDown]
        public void TearDown() => fixtures.DestroyAll();

        [Test]
        public void BuildMap_BeforeAnyContract_IsStoryOnly()
        {
            LevelSelector selector = Selector();
            PlayerData playerData = new();
            fixtures.AddComplete(playerData, "01_01", 1);

            MapRun run = MapRunCookies.BuildMap(selector, playerData);

            Assert.AreEqual(2, run.Levels.Count);
            Assert.AreEqual(2, run.Progress.Count);
            Assert.AreEqual(-1, run.FocusIndex);
            Assert.AreEqual(0, run.FutureSize);
        }

        [Test]
        public void BuildMap_AfterChapterOne_AddsTheBoardAndKeepsTheStoryPulse()
        {
            LevelSelector selector = Selector();

            MapRun run = MapRunCookies.BuildMap(selector, StorySolved());

            Assert.AreEqual(4, run.Levels.Count);
            Assert.AreEqual(1, run.FocusIndex);
            Assert.AreEqual(1, run.Progress.CurrentIndex);
            Assert.IsTrue(run.Progress.IsOpened(2));
            Assert.IsFalse(run.Progress.IsSolved(2));
            Assert.AreEqual(0, run.FutureSize);
        }

        [Test]
        public void BuildMap_WithAnUnfinishedChapter_KeepsThePulseOnTheStory()
        {
            LevelSelector selector = SelectorWithLaterChapter();
            PlayerData playerData = new();
            fixtures.AddComplete(playerData, "01_01", 1);
            fixtures.AddComplete(playerData, "01_02", 1);

            MapRun run = MapRunCookies.BuildMap(selector, playerData);

            Assert.AreEqual(5, run.Levels.Count);
            Assert.AreEqual(2, run.FocusIndex);
            Assert.AreEqual(2, run.Progress.CurrentIndex);
            Assert.AreEqual(2, RunJobs.FromLevels(run.Levels, run.Progress)[2].State);
        }

        [Test]
        public void BuildMap_AfterTheEnding_OpensEveryPostStoryJob()
        {
            LevelSelector selector = Selector();

            MapRun run = MapRunCookies.BuildMap(selector, StoryComplete());

            Assert.AreEqual(4, run.Levels.Count);
            Assert.AreEqual(2, run.FocusIndex);
            Assert.AreEqual(2, run.Progress.CurrentIndex);
            Assert.AreEqual(2, run.FutureSize);

            JobEntry[] entries = RunJobs.FromLevels(run.Levels, run.Progress);
            Assert.AreEqual(JobState.Solved, entries[0].State);
            Assert.AreEqual(JobState.Solved, entries[1].State);
            Assert.AreEqual(JobState.Current, entries[2].State);
            Assert.AreEqual(JobState.Current, entries[3].State);
        }

        [Test]
        public void BuildMap_ReloadsPostStoryStarsWithoutChangingStoryCoverage()
        {
            LevelSelector selector = Selector();
            PlayerData playerData = StoryComplete();
            RunProgressCookies.RecordSolve(playerData, "90_02", 3);

            MapRun run = MapRunCookies.BuildMap(selector, playerData);

            Assert.AreEqual(3, run.Progress.Stars(3));
            Assert.AreEqual(2, run.FocusIndex);
            Assert.AreEqual(2, RunProgressCookies.Build(selector, playerData).SolvedCount);
        }

        [Test]
        public void BuildMap_AfterTheEnding_KeepsPostStoryLate()
        {
            LevelSelector selector = Selector();
            PlayerData playerData = StoryComplete();
            LateDeliveryCookies.Record(playerData, "90_01");

            MapRun run = MapRunCookies.BuildMap(selector, playerData);

            Assert.AreEqual(0, run.Progress.Late(0));
            Assert.AreEqual(1, run.Progress.Late(2));
        }

        [Test]
        public void BuildMap_AllPostStorySolved_FocusesTheLastJob()
        {
            LevelSelector selector = Selector();
            PlayerData playerData = StoryComplete();
            RunProgressCookies.RecordSolve(playerData, "90_01", 1);
            RunProgressCookies.RecordSolve(playerData, "90_02", 2);

            MapRun run = MapRunCookies.BuildMap(selector, playerData);

            Assert.AreEqual(3, run.FocusIndex);
            Assert.AreEqual(3, run.Progress.CurrentIndex);
        }

        [Test]
        public void BuildMapRun_PlacesTheFutureSlotAfterTheBoard()
        {
            LevelSelector selector = Selector();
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
            LevelSelector selector = Selector();
            MapRun endingRun = MapRunCookies.BuildMap(selector, StoryComplete());
            MapRun nextRun = MapRunCookies.BuildMap(selector, StoryComplete());

            PuzzleMap ending = RunMap.Build(endingRun);
            PuzzleMap next = RunMap.Build(nextRun);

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

        [Test]
        public void StoryMap_IgnoresBoardStars()
        {
            LevelSelector selector = Selector();
            PlayerData playerData = StoryComplete();
            RunProgressCookies.RecordSolve(playerData, "90_02", 3);

            PuzzleMap storyMap = RunMap.Build(
                selector, RunProgressCookies.Build(selector, playerData));
            PuzzleMap composed = RunMap.Build(MapRunCookies.BuildMap(selector, playerData));

            Assert.AreEqual(2, storyMap.TotalStars);
            Assert.AreEqual(5, composed.TotalStars);
        }

        [Test]
        public void ShouldPlayEnding_WaitsForTheStoryAndPlaysOnce()
        {
            LevelSelector selector = Selector();
            PlayerData playerData = StorySolved();
            RunProgress story = RunProgressCookies.Build(selector, playerData);

            Assert.IsTrue(RunProgressCookies.ShouldPlayEnding(story, playerData));

            RunProgressCookies.MarkEndingSeen(playerData, story.Count);

            Assert.IsFalse(RunProgressCookies.ShouldPlayEnding(story, playerData));
        }

        [Test]
        public void ShouldPlayEnding_IsFalseBeforeTheStoryCompletes()
        {
            LevelSelector selector = Selector();
            PlayerData playerData = new();
            fixtures.AddComplete(playerData, "01_01", 1);
            RunProgress story = RunProgressCookies.Build(selector, playerData);

            Assert.IsFalse(RunProgressCookies.ShouldPlayEnding(story, playerData));
        }

        [Test]
        public void BoardBulletin_IsNotDueBeforeTheFirstContractOpens()
        {
            LevelSelector selector = Selector();
            PlayerData playerData = new();
            fixtures.AddComplete(playerData, "01_01", 1);

            Assert.IsFalse(MapRunCookies.IsBoardBulletinDue(selector, playerData));
        }

        [Test]
        public void BoardBulletin_IsDueWithTheFirstOpenContract()
        {
            LevelSelector selector = Selector();

            Assert.IsTrue(MapRunCookies.IsBoardBulletinDue(selector, StorySolved()));
        }

        [Test]
        public void BoardBulletin_IsNotDueWithoutPostStoryLevels()
        {
            LevelSelector selector = fixtures.Selector(
                fixtures.Puzzle("01_01"), fixtures.Puzzle("01_02"));

            Assert.IsFalse(MapRunCookies.IsBoardBulletinDue(selector, StoryComplete()));
        }

        [Test]
        public void BoardBulletin_PlaysOnce()
        {
            LevelSelector selector = Selector();
            PlayerData playerData = StorySolved();

            Assert.IsTrue(MapRunCookies.IsBoardBulletinDue(selector, playerData));
            MapRunCookies.MarkBoardBulletinSeen(playerData);
            Assert.IsFalse(MapRunCookies.IsBoardBulletinDue(selector, playerData));
        }

        [Test]
        public void PulseIndex_UsesTheComposedFocus()
        {
            LevelSelector selector = Selector();
            MapRun run = MapRunCookies.BuildMap(selector, StoryComplete());

            PuzzleMap map = RunMap.Build(run);

            Assert.AreEqual(2, map.PulseIndex);
        }

        [Test]
        public void PulseIndex_FallsBackToTheHighestCurrent()
        {
            PuzzleData[] levels = { fixtures.Puzzle("01_01"), fixtures.Puzzle("01_02") };
            RunProgress progress = RunProgress.FromSolved(
                2, 1, new[] { true, false }, new[] { 1, 0 }, highestOpened: 1);

            PuzzleMap map = RunMap.Build(levels, progress);

            Assert.AreEqual(1, map.PulseIndex);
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

        private LevelSelector Selector() =>
            fixtures.SelectorWithPostStory(
                new[] { fixtures.Puzzle("01_01"), fixtures.Puzzle("01_02") },
                new[] { fixtures.Puzzle("90_01"), fixtures.Puzzle("90_02") });

        private LevelSelector SelectorWithLaterChapter() =>
            fixtures.SelectorWithChapters(
                new[]
                {
                    fixtures.Chapter(
                        "01", fixtures.Puzzle("01_01"), fixtures.Puzzle("01_02")),
                    fixtures.Chapter("02", fixtures.Puzzle("02_01"))
                },
                new[]
                {
                    fixtures.Chapter(
                        "90", fixtures.Puzzle("90_01"), fixtures.Puzzle("90_02"))
                });
    }
}
