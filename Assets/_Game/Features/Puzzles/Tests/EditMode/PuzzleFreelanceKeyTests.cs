using NUnit.Framework;
using UnityEngine.Localization.Tables;

namespace DigitalLove.Game.SpaceShaping.Tests.EditMode
{
    public class PuzzleFreelanceKeyTests
    {
        private const string TablePath =
            "Assets/_Game/Resources/Localization/Levels/Levels_en.asset";

        [Test]
        public void LaunchCards_HaveClientCargoAndTitle()
        {
            StringTable table = UnityEditor.AssetDatabase.LoadAssetAtPath<StringTable>(TablePath);
            Assert.IsNotNull(table, TablePath);
            Assert.IsFalse(string.IsNullOrEmpty(Entry(table, "chapter_90_title")));
            for (int i = 1; i <= 10; i++)
            {
                string id = $"90_{i:D2}";
                Assert.IsFalse(string.IsNullOrEmpty(Entry(table, $"level_{id}_init_client")), id);
                Assert.IsFalse(string.IsNullOrEmpty(Entry(table, $"level_{id}_init_cargo")), id);
            }
        }

        [Test]
        public void BoardBulletin_HasBothLines()
        {
            StringTable table = UnityEditor.AssetDatabase.LoadAssetAtPath<StringTable>(TablePath);
            Assert.IsNotNull(table, TablePath);
            Assert.IsFalse(string.IsNullOrEmpty(Entry(table, "freelance_board_bulletin_01")));
            Assert.IsFalse(string.IsNullOrEmpty(Entry(table, "freelance_board_bulletin_02")));
        }

        [Test]
        public void SignOffPool_HasEveryLine()
        {
            StringTable table = UnityEditor.AssetDatabase.LoadAssetAtPath<StringTable>(TablePath);
            Assert.IsNotNull(table, TablePath);
            for (int ordinal = 1; ordinal <= 6; ordinal++)
            {
                string key = FreelanceSignOff.KeyFor(ordinal);
                Assert.IsFalse(string.IsNullOrEmpty(Entry(table, key)), key);
            }
        }

        [Test]
        public void LaunchCards_HaveNoStoryKeys()
        {
            StringTable table = UnityEditor.AssetDatabase.LoadAssetAtPath<StringTable>(TablePath);
            Assert.IsNotNull(table, TablePath);

            string[] suffixes = { "", "_win", "_laughing", "_angry", "_confused", "_annoyed", "_surprised" };
            for (int i = 1; i <= 10; i++)
            {
                string id = $"90_{i:D2}";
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

        private static string Entry(StringTable table, string key) => table.GetEntry(key)?.Value;
    }
}
