using StringInterpolationDemo;

namespace Tests
{
    public class LoweredStringsUnitTest
    {
        [TestCase(99)]
        [TestCase(1)]
        public void WhenHandlerIsUsedByHand_ReturnsSameTextAsInterpolatedString(int bottles)
        {
            string expected = BasicStrings.ThisManyBottlesOfBeerOnTheWall(bottles);

            string actual = LoweredStrings.ThisManyBottlesOfBeerOnTheWall(bottles);

            Assert.That(actual, Is.EqualTo(expected));
        }
    }
}
