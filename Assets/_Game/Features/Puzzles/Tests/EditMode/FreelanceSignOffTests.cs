using NUnit.Framework;

namespace DigitalLove.Game.SpaceShaping.Tests.EditMode
{
    public class FreelanceSignOffTests
    {
        [Test]
        public void KeyFor_RotatesBySlot()
        {
            Assert.AreEqual("freelance_complete_01", FreelanceSignOff.KeyFor(1));
            Assert.AreEqual("freelance_complete_02", FreelanceSignOff.KeyFor(2));
            Assert.AreEqual("freelance_complete_06", FreelanceSignOff.KeyFor(6));
            Assert.AreEqual("freelance_complete_01", FreelanceSignOff.KeyFor(7));
        }

        [Test]
        public void KeyFor_ClampsBelowTheFirstSlot()
        {
            Assert.AreEqual("freelance_complete_01", FreelanceSignOff.KeyFor(0));
            Assert.AreEqual("freelance_complete_01", FreelanceSignOff.KeyFor(-3));
        }
    }
}
