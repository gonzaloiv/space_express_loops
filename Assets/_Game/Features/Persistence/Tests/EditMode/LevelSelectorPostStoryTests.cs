using System.Collections.Generic;
using DigitalLove.Casual.Levels;
using DigitalLove.Game.SpaceShaping;
using NUnit.Framework;

namespace DigitalLove.Game.Persistence.Tests
{
    public class LevelSelectorPostStoryTests
    {
        private readonly ProgressFixtures fixtures = new();

        [TearDown]
        public void TearDown() => fixtures.DestroyAll();

        [Test]
        public void TotalLevelsCount_IgnoresThePostStoryChapter()
        {
            LevelSelector selector = Selector();

            Assert.AreEqual(2, selector.TotalLevelsCount);
        }

        [Test]
        public void GetChapter_ResolvesThePostStoryLevelAndId()
        {
            LevelSelector selector = Selector();
            PuzzleData postStory = selector.GetLevelData<PuzzleData>("90_02");
            Assert.IsNotNull(postStory);

            Assert.AreEqual("90", selector.GetChapter(postStory).id);
            Assert.AreEqual("90", selector.GetChapter("90").id);
        }

        [Test]
        public void GetLevelOrdinal_CountsPostStorySlots()
        {
            LevelSelector selector = Selector();
            PuzzleData postStory = selector.GetLevelData<PuzzleData>("90_02");
            Assert.IsNotNull(postStory);

            Assert.AreEqual(2, selector.GetLevelOrdinal(postStory));
        }

        [Test]
        public void GetPostStoryLevels_ReturnsThemInChapterOrder()
        {
            LevelSelector selector = Selector();

            List<PuzzleData> levels = selector.GetPostStoryLevels<PuzzleData>();

            Assert.AreEqual(2, levels.Count);
            Assert.AreEqual("90_01", levels[0].id);
            Assert.AreEqual("90_02", levels[1].id);
        }

        [Test]
        public void IsPostStory_IsTrueForThePostStoryChapterOnly()
        {
            LevelSelector selector = Selector();

            Assert.IsTrue(selector.IsPostStory(selector.GetLevelData<PuzzleData>("90_01")));
            Assert.IsFalse(selector.IsPostStory(selector.GetLevelData<PuzzleData>("01_01")));
            Assert.IsFalse(selector.IsPostStory(null));
        }

        private LevelSelector Selector() =>
            fixtures.SelectorWithPostStory(
                new[] { fixtures.Puzzle("01_01"), fixtures.Puzzle("01_02") },
                new[] { fixtures.Puzzle("90_01"), fixtures.Puzzle("90_02") });
    }
}
