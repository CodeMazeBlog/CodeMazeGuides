using System.Globalization;

namespace Tests
{
    public class CultureUnitTest
    {
        [SetCulture("de-DE")]
        [Test]
        public void WhenStringCreateGetsInvariantCulture_IgnoresCurrentCulture()
        {
            double total = 1234.5;

            string current = $"Total: {total:N2}";
            string invariant = string.Create(CultureInfo.InvariantCulture, $"Total: {total:N2}");

            Assert.That(current, Is.EqualTo("Total: 1.234,50"));
            Assert.That(invariant, Is.EqualTo("Total: 1,234.50"));
        }

        [Test]
        public void WhenIFormattableGetsFormatArgument_IgnoresIt()
        {
            DateTime date = new(2022, 11, 12, 13, 14, 15, DateTimeKind.Utc);
            IFormattable message = $"Date is: {date}";
            var culture = CultureInfo.GetCultureInfo("sv-SE");

            Assert.That(message.ToString("D", culture), Is.EqualTo(message.ToString(null, culture)));
        }
    }
}
