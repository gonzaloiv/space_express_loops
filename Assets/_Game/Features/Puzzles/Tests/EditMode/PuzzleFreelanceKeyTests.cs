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

        private static string Entry(StringTable table, string key) => table.GetEntry(key)?.Value;
    }
}
