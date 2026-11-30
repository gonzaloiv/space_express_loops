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

        [Test]
        public void FreelanceRows_AreUnique()
        {
            for (int i = 0; i < PuzzleFreelanceContracts.Jobs.Length; i++)
            {
                for (int j = i + 1; j < PuzzleFreelanceContracts.Jobs.Length; j++)
                    Assert.AreNotEqual(
                        PuzzleFreelanceContracts.Jobs[i].Id, PuzzleFreelanceContracts.Jobs[j].Id);
            }
        }
    }
}
