using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace DateTimeOperatorsTest
{
    [TestClass]
    public class DateTimeUnitTest
    {
        [TestMethod]
        public void GivenDateAndTimeSpan_WhenAdding_ThenPlusAndAddReturnEqual()
        {
            var dt = new DateTime(2022, 1, 1);
            var ts = new TimeSpan(20, 4, 2, 1);
            var expected = new DateTime(2022, 1, 21, 4, 2, 1);

            Assert.AreEqual(expected, dt + ts);
            Assert.AreEqual(expected, dt.Add(ts));
            Assert.AreEqual(expected, dt.AddDays(20).AddHours(4).AddMinutes(2).AddSeconds(1));
        }

        [TestMethod]
        public void GivenTwoDifferentDates_WhenSubtracting_ThenReturnTimeSpan()
        {
            var dt = new DateTime(2022, 1, 1);
            var dt1 = new DateTime(2023, 1, 1);
            var expected = new TimeSpan(365, 0, 0, 0);

            Assert.AreEqual(expected, dt1 - dt);
            Assert.AreEqual(expected, dt1.Subtract(dt));
        }

        [TestMethod]
        public void GivenDateAndTimeSpan_WhenSubtracting_ThenReturnDateTime()
        {
            var dt = new DateTime(2022, 1, 1);
            var ts = new TimeSpan(20, 4, 2, 1);
            var expected = new DateTime(2021, 12, 11, 19, 57, 59);

            Assert.AreEqual(expected, dt - ts);
            Assert.AreEqual(expected, dt.Subtract(ts));
            Assert.AreEqual(expected, dt.Add(-ts));
        }

        [TestMethod]
        public void GivenTwoEqualDates_WhenTheyAreSame_ThenReturnEqual()
        {
            var dt = new DateTime(2022, 1, 1);
            var sameDt = new DateTime(2022, 1, 1);

            Assert.IsTrue(dt == sameDt);
            Assert.IsTrue(dt.Equals(sameDt));
        }

        [TestMethod]
        public void GivenSameClockTimeAndDifferentKind_WhenCheckingEquality_ThenReturnEqual()
        {
            var utc = new DateTime(2022, 1, 1, 9, 0, 0, DateTimeKind.Utc);
            var local = new DateTime(2022, 1, 1, 9, 0, 0, DateTimeKind.Local);

            Assert.IsTrue(utc == local);
        }

        [TestMethod]
        public void GivenTwoNotEqualDates_WhenTheyAreNotSame_ThenReturnNotEqual()
        {
            var dt = new DateTime(2022, 1, 1);
            var dt1 = new DateTime(2023, 1, 1);

            Assert.IsTrue(dt != dt1);
            Assert.IsTrue(!dt.Equals(dt1));
        }

        [TestMethod]
        public void GivenTwoNotEqualDates_WhenTheyAreNotSame_ThenCompareAndReturnGreaterThan()
        {
            var dt = new DateTime(2022, 1, 1);
            var dt1 = new DateTime(2023, 1, 1);

            Assert.IsTrue(dt1 > dt);
            Assert.IsTrue(DateTime.Compare(dt1, dt) > 0);
            Assert.IsTrue(dt1.CompareTo(dt) > 0);
        }

        [TestMethod]
        public void GivenLaterOrSameDate_WhenComparing_ThenReturnGreaterThanOrEqual()
        {
            var dt = new DateTime(2022, 1, 1);
            var dt1 = new DateTime(2023, 1, 1);
            var sameDt = new DateTime(2022, 1, 1);

            Assert.IsTrue(dt1 >= dt);
            Assert.IsTrue(dt >= sameDt);
            Assert.IsTrue(DateTime.Compare(dt1, dt) >= 0);
            Assert.IsTrue(dt.CompareTo(sameDt) >= 0);
        }

        [TestMethod]
        public void GivenTwoNotEqualDates_WhenTheyAreNotSame_ThenReturnLessThan()
        {
            var dt = new DateTime(2022, 1, 1);
            var dt1 = new DateTime(2023, 1, 1);

            Assert.IsTrue(dt < dt1);
            Assert.IsTrue(DateTime.Compare(dt, dt1) < 0);
            Assert.IsTrue(dt.CompareTo(dt1) < 0);
        }

        [TestMethod]
        public void GivenEarlierOrSameDate_WhenComparing_ThenReturnLessThanOrEqual()
        {
            var dt = new DateTime(2022, 1, 1);
            var dt1 = new DateTime(2023, 1, 1);
            var sameDt = new DateTime(2022, 1, 1);

            Assert.IsTrue(dt <= dt1);
            Assert.IsTrue(dt <= sameDt);
            Assert.IsTrue(DateTime.Compare(dt, dt1) <= 0);
            Assert.IsTrue(dt.CompareTo(sameDt) <= 0);
        }

        [TestMethod]
        public void GivenNullableDate_WhenOneSideIsNull_ThenOrderingReturnsFalse()
        {
            DateTime? missing = null;
            var dt = new DateTime(2022, 1, 1);
            var ts = new TimeSpan(20, 4, 2, 1);

            Assert.IsFalse(missing < dt);
            Assert.IsFalse(missing > dt);
            Assert.IsNull(missing + ts);
        }

        [TestMethod]
        public void GivenMaxValue_WhenAddingTimeSpan_ThenThrowArgumentOutOfRangeException()
        {
            var ts = new TimeSpan(20, 4, 2, 1);

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => DateTime.MaxValue + ts);
        }
    }
}
