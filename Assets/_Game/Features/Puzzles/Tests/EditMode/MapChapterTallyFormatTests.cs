using NUnit.Framework;
using UnityEngine.Localization.Tables;

namespace DigitalLove.Game.SpaceShaping.Tests.EditMode
{
    public class MapChapterTallyFormatTests
    {
        private const string TablePath =
            "Assets/_Game/Resources/Localization/Global/Global_en.asset";

        [Test]
        public void Tally_FormatsTheLateCount()
        {
            StringTable table = UnityEditor.AssetDatabase.LoadAssetAtPath<StringTable>(TablePath);
            Assert.IsNotNull(table, TablePath);
            StringTableEntry entry = table.GetEntry("map_chapter_tally");
            Assert.IsNotNull(entry, "map_chapter_tally");

            string text = string.Format(entry.Value, 5, 7, 9, 15, 12);

            StringAssert.Contains("JOBS 5/7", text);
            StringAssert.Contains("STARS 9/15", text);
            StringAssert.Contains("LATE 12", text);
        }
    }
}
