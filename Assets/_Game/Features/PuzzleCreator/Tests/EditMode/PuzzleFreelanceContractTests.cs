using NUnit.Framework;

namespace DigitalLove.Game.SpaceShaping.Creator.Tests.EditMode
{
    public class PuzzleFreelanceContractTests
    {
        [Test]
        public void FreelanceRows_CoverTheTwentySlots()
        {
            Assert.AreEqual(20, PuzzleFreelanceContracts.Jobs.Length);
            for (int i = 0; i < PuzzleFreelanceContracts.Jobs.Length; i++)
                Assert.AreEqual($"90_{i + 1:D2}", PuzzleFreelanceContracts.Jobs[i].Id);
        }

        // A sunless row fails every sun rule but Any.
        [TestCase("90_13")]
        [TestCase("90_17")]
        public void DarkRows_HaveNoSunAndAnyRule(string id)
        {
            PuzzleJobContract row = Row(id);

            Assert.IsFalse(row.HasSun);
            Assert.AreEqual(PuzzleSunRule.Any, row.SunRule);
        }

        [Test]
        public void BodyRows_CarryTheirBodies()
        {
            PuzzleJobContract repulsor = Row("90_11");
            PuzzleJobContract anchor = Row("90_12");

            Assert.AreEqual(1, repulsor.Pushes);
            Assert.AreEqual(1, repulsor.Zones);
            Assert.AreEqual(1, anchor.Anchors);
        }

        private static PuzzleJobContract Row(string id)
        {
            PuzzleJobContract[] jobs = PuzzleFreelanceContracts.Jobs;
            for (int i = 0; i < jobs.Length; i++)
            {
                if (jobs[i].Id == id)
                    return jobs[i];
            }

            Assert.Fail($"No row {id}.");
            return default;
        }
    }
}
