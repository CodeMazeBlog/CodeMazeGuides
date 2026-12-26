using DifferentTypesOfCommentsInCSharp;

namespace Tests
{
    [TestClass]
    public class CommentingPracticesUnitTest
    {
        [TestMethod]
        public void GivenHalfACent_WhenRoundingAwayFromZero_ThenTheResultIsRoundedUp()
        {
            Assert.AreEqual(0.13m, CommentingPractices.RoundInvoiceAmount());
            Assert.AreEqual(0.12m, Math.Round(0.125m, 2));
        }
    }
}
