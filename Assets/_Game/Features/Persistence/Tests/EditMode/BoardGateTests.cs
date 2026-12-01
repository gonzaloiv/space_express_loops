using DigitalLove.Casual.Levels;
using DigitalLove.DataAccess;
using NUnit.Framework;

namespace DigitalLove.Game.Persistence.Tests
{
    public class BoardGateTests
    {
        private readonly ProgressFixtures fixtures = new();

        [TearDown]
        public void TearDown() => fixtures.DestroyAll();

        [Test]
        public void Opened_SinglesStayShutUntilTheirChapterIsPassed()
        {
            LevelSelector selector = Selector();
            PlayerData playerData = new();
            fixtures.AddComplete(playerData, "01_01", 1);

            Assert.IsFalse(BoardGate.Opened(selector, playerData)[0]);

            fixtures.AddComplete(playerData, "01_02", 1);

            Assert.IsTrue(BoardGate.Opened(selector, playerData)[0]);
        }

        [Test]
        public void Opened_FleetsWaitForTheFleetChapter()
        {
            LevelSelector selector = Selector();
            PlayerData playerData = ChapterOne();

            Assert.IsFalse(BoardGate.Opened(selector, playerData)[1]);

            Complete(playerData, "02_01", "02_02");

            Assert.IsTrue(BoardGate.Opened(selector, playerData)[1]);
        }

        [Test]
        public void Opened_AnchorContractsWaitForTheAnchorChapter()
        {
            LevelSelector selector = Selector();
            PlayerData playerData = ChapterOne();

            Assert.IsFalse(BoardGate.Opened(selector, playerData)[2]);

            Complete(playerData, "02_01", "02_02");

            Assert.IsTrue(BoardGate.Opened(selector, playerData)[2]);
        }

        [Test]
        public void Opened_RepulsorContractsWaitForTheRepulsorChapter()
        {
            LevelSelector selector = Selector();
            PlayerData playerData = ChapterOne();
            Complete(playerData, "02_01", "02_02");

            Assert.IsFalse(BoardGate.Opened(selector, playerData)[3]);

            Complete(playerData, "03_01", "03_02");

            Assert.IsTrue(BoardGate.Opened(selector, playerData)[3]);
        }

        [Test]
        public void Opened_SunlessContractsWaitForTheFirstSunlessStoryJob()
        {
            LevelSelector selector = Selector();
            PlayerData playerData = ChapterOne();
            Complete(playerData, "02_01", "02_02");
            fixtures.AddComplete(playerData, "03_02", 1);

            Assert.IsFalse(BoardGate.Opened(selector, playerData)[4]);

            fixtures.AddComplete(playerData, "03_01", 1);

            Assert.IsTrue(BoardGate.Opened(selector, playerData)[4]);
        }

        [Test]
        public void Opened_SunlessContractsStayShutWithoutASunlessStoryJob()
        {
            LevelSelector selector = LitStoryWithSunlessContract();
            PlayerData playerData = new();
            Complete(playerData, "01_01", "02_01");

            Assert.IsFalse(BoardGate.Opened(selector, playerData)[0]);
        }

        // The story's only sunless job is a single (a lit 02_05, a dark 03_02): a dark fleet waits for
        // its chapter instead of staying shut for want of one job with both traits.
        [Test]
        public void Opened_TraitsAreCheckedApart_ADarkFleetWaitsForTheLatestChapter()
        {
            LevelSelector selector = fixtures.SelectorWithChapters(
                new[]
                {
                    fixtures.Chapter("01", fixtures.Puzzle("01_01")),
                    fixtures.Chapter("02", fixtures.Puzzle("02_01", ships: 2)),
                    fixtures.Chapter("03", fixtures.Puzzle("03_01", sun: false))
                },
                new[] { fixtures.Chapter("90", fixtures.Puzzle("90_13", ships: 2, sun: false)) });
            PlayerData playerData = new();
            Complete(playerData, "01_01", "02_01");

            Assert.IsFalse(BoardGate.Opened(selector, playerData)[0]);

            fixtures.AddComplete(playerData, "03_01", 1);

            Assert.IsTrue(BoardGate.Opened(selector, playerData)[0]);
        }

        private LevelSelector Selector() =>
            fixtures.SelectorWithChapters(
                new[]
                {
                    fixtures.Chapter(
                        "01", fixtures.Puzzle("01_01"), fixtures.Puzzle("01_02")),
                    fixtures.Chapter(
                        "02", fixtures.Puzzle("02_01", ships: 2),
                        fixtures.Puzzle("02_02", ships: 2, anchor: true)),
                    fixtures.Chapter(
                        "03", fixtures.Puzzle("03_01", sun: false),
                        fixtures.Puzzle("03_02", repulsor: true))
                },
                new[]
                {
                    fixtures.Chapter(
                        "90", fixtures.Puzzle("90_01"), fixtures.Puzzle("90_06", ships: 2),
                        fixtures.Puzzle("90_11", anchor: true),
                        fixtures.Puzzle("90_12", repulsor: true),
                        fixtures.Puzzle("90_13", sun: false))
                });

        private LevelSelector LitStoryWithSunlessContract() =>
            fixtures.SelectorWithChapters(
                new[]
                {
                    fixtures.Chapter("01", fixtures.Puzzle("01_01")),
                    fixtures.Chapter("02", fixtures.Puzzle("02_01"))
                },
                new[] { fixtures.Chapter("90", fixtures.Puzzle("90_13", sun: false)) });

        private PlayerData ChapterOne()
        {
            PlayerData playerData = new();
            Complete(playerData, "01_01", "01_02");
            return playerData;
        }

        private void Complete(PlayerData playerData, params string[] levels)
        {
            for (int i = 0; i < levels.Length; i++)
                fixtures.AddComplete(playerData, levels[i], 1);
        }
    }
}
