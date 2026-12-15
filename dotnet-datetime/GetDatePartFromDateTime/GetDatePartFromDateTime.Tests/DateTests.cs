using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;

namespace GetDatePartFromDateTime.Tests
{
    [TestClass]
    public class DateTests
    {
        [TestMethod]
        public void GivenDate_WhenGetDateProperty_ThenDateComponentsAreEqual()
        {
            var fullDate = new DateTime(2022, 02, 14, 10, 40, 00);

            var datePart = fullDate.Date;

            Assert.IsTrue(datePart.Year == fullDate.Year && datePart.Month == fullDate.Month && datePart.Day == fullDate.Day);
        }

        [TestMethod]
        public void GivenDate_WhenGetDateProperty_ThenRemovesHourData()
        {
            var fullDate = new DateTime(2022, 12, 14, 11, 23, 34);

            var datePart = fullDate.Date;

            Assert.IsTrue(datePart.Hour != fullDate.Hour && datePart.Minute != fullDate.Minute && datePart.Second != fullDate.Second);
        }

        [TestMethod]
        public void GivenDate_WhenGetDateProperty_ThenSetsHourPartToDefault()
        {
            var fullDate = new DateTime(2012, 10, 11, 11, 23, 34);

            var datePart = fullDate.Date;

            Assert.IsTrue(datePart.Hour == 0 && datePart.Minute == 0 && datePart.Second == 0);
        }

        [TestMethod]
        public void GivenUtcDate_WhenGetDateProperty_ThenKindIsKept()
        {
            var fullDate = new DateTime(2022, 02, 14, 10, 40, 00, DateTimeKind.Utc);

            Assert.AreEqual(DateTimeKind.Utc, fullDate.Date.Kind);
        }

        [TestMethod]
        public void GivenToday_WhenCompareToNowDate_ThenTimeIsMidnight()
        {
            var today = DateTime.Today;

            Assert.AreEqual(TimeSpan.Zero, today.TimeOfDay);
            Assert.AreEqual(DateTimeKind.Local, today.Kind);
        }

        [TestMethod]
        public void GivenDate_WhenCopyToDateOnly_ThenCreatesCorrectDate()
        {
            var date = new DateTime(2021, 7, 8, 11, 10, 9);
            var dateOnly = new DateOnly(date.Year, date.Month, date.Day);

            Assert.IsTrue(dateOnly.Year == date.Year && dateOnly.Month == date.Month && dateOnly.Day == date.Day);
        }

        [TestMethod]
        public void GivenDate_WhenFromDateTime_ThenEqualsCopiedDateOnly()
        {
            var date = new DateTime(2021, 7, 8, 11, 10, 9);

            Assert.AreEqual(new DateOnly(2021, 7, 8), DateOnly.FromDateTime(date));
        }

        [TestMethod]
        public void GivenDate_WhenFormat_ThenComponentsDisplayedCorrectly()
        {
            var date = new DateTime(2021, 7, 8, 11, 10, 9);
            var invariant = CultureInfo.InvariantCulture;

            Assert.IsTrue(date.ToString("MMM", invariant) == "Jul" && date.ToString("dd", invariant) == "08" && date.ToString("yy", invariant) == "21");
        }

        [TestMethod]
        public void GivenGermanCulture_WhenFormatWithSlash_ThenCultureSeparatorIsUsed()
        {
            var date = new DateTime(2022, 02, 14, 10, 40, 00);

            Assert.AreEqual("02.14.2022", date.ToString("MM/dd/yyyy", CultureInfo.GetCultureInfo("de-DE")));
            Assert.AreEqual("02/14/2022", date.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
        }
    }
}
