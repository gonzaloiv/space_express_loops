using DigitalLove.Casual.Levels;
using NUnit.Framework;
using UnityEngine.Localization.Tables;

namespace DigitalLove.Game.SpaceShaping.Tests.EditMode
{
    public class PuzzleFreelanceKeyTests
    {
        private const string TablePath =
            "Assets/_Game/Resources/Localization/Levels/Levels_en.asset";
        private const string ChapterPath = "Assets/_Game/Resources/Chapters/90.asset";

        [Test]
        public void FreelanceCards_HaveClientCargoAndTitle()
        {
            StringTable table = LoadTable();
            Assert.IsFalse(string.IsNullOrEmpty(Entry(table, "chapter_90_title")));

            string[] ids = ChapterLevelIds();
            for (int i = 0; i < ids.Length; i++)
            {
                string id = ids[i];
                Assert.IsFalse(string.IsNullOrEmpty(Entry(table, $"level_{id}_init_client")), id);
                Assert.IsFalse(string.IsNullOrEmpty(Entry(table, $"level_{id}_init_cargo")), id);
            }
        }

        [Test]
        public void BoardBulletin_HasBothLines()
        {
            StringTable table = LoadTable();
            Assert.IsFalse(string.IsNullOrEmpty(Entry(table, "freelance_board_bulletin_01")));
            Assert.IsFalse(string.IsNullOrEmpty(Entry(table, "freelance_board_bulletin_02")));
        }

        [Test]
        public void SignOffPool_HasEveryLine()
        {
            StringTable table = LoadTable();
            for (int ordinal = 1; ordinal <= 6; ordinal++)
            {
                string key = FreelanceSignOff.KeyFor(ordinal);
                Assert.IsFalse(string.IsNullOrEmpty(Entry(table, key)), key);
            }
        }

        [Test]
        public void FreelanceCards_HaveNoStoryKeys()
        {
            StringTable table = LoadTable();

            string[] suffixes = { "", "_win", "_laughing", "_angry", "_confused", "_annoyed", "_surprised" };
            string[] ids = ChapterLevelIds();
            for (int i = 0; i < ids.Length; i++)
            {
                string id = ids[i];
                Assert.IsNull(table.GetEntry($"level_{id}_init_manual_entry"), id + " manual");
                for (int n = 1; n <= 6; n++)
                {
                    for (int s = 0; s < suffixes.Length; s++)
                    {
                        string suffix = suffixes[s];
                        Assert.IsNull(
                            table.GetEntry($"level_{id}_init_{n:D2}{suffix}"),
                            $"{id} init {n:D2}{suffix}");
                        Assert.IsNull(
                            table.GetEntry($"level_{id}_complete_{n:D2}{suffix}"),
                            $"{id} complete {n:D2}{suffix}");
                    }
                }

                for (int s = 0; s < suffixes.Length; s++)
                    Assert.IsNull(table.GetEntry($"level_{id}_fail{suffixes[s]}"), $"{id} fail");
            }

            for (int n = 1; n <= 6; n++)
                Assert.IsNull(table.GetEntry($"chapter_90_init_{n:D2}"), $"chapter init {n:D2}");
            Assert.IsNull(table.GetEntry("chapter_90_init"));
            Assert.IsNull(table.GetEntry("chapter_90_bulletin"));
        }

        private static StringTable LoadTable()
        {
            StringTable table = UnityEditor.AssetDatabase.LoadAssetAtPath<StringTable>(TablePath);
            Assert.IsNotNull(table, TablePath);
            return table;
        }

        // The cards track the slots the chapter actually lists: ten today, twenty once U2 appends them.
        private static string[] ChapterLevelIds()
        {
            ChapterData chapter =
                UnityEditor.AssetDatabase.LoadAssetAtPath<ChapterData>(ChapterPath);
            Assert.IsNotNull(chapter, ChapterPath);
            Assert.GreaterOrEqual(chapter.levels.Length, 10, ChapterPath);

            string[] ids = new string[chapter.levels.Length];
            for (int i = 0; i < chapter.levels.Length; i++)
            {
                Assert.IsNotNull(chapter.levels[i], $"{ChapterPath} slot {i}");
                ids[i] = chapter.levels[i].id;
            }
            return ids;
        }

        private static string Entry(StringTable table, string key) => table.GetEntry(key)?.Value;
    }
}
