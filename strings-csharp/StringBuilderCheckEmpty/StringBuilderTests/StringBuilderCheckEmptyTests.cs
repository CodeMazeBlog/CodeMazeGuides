using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Text;

namespace StringBuilderTests
{
    [TestClass]
    public class StringBuilderCheckEmptyTests
    {
        [TestMethod]
        public void GivenStringBuilder_WhenZeroChar_ThenLengthEqualZero()
        {
            var emptyStringBuilder = new StringBuilder();

            Assert.AreEqual(0, emptyStringBuilder.Length);
        }

        [TestMethod]
        public void GivenStringBuilder_WhenConvertedToString_ThenStringEqualZero()
        {
            var emptyStringBuilder = new StringBuilder();

            var converted2String = emptyStringBuilder.ToString();

            Assert.AreEqual(string.Empty, converted2String);
        }

        [TestMethod]
        public void GivenNullStringBuilder_WhenCheckedWithPattern_ThenNullOrEmptyIsTrue()
        {
            StringBuilder? missingStringBuilder = null;

            var isNullOrEmpty = missingStringBuilder is null or { Length: 0 };

            Assert.IsTrue(isNullOrEmpty);
        }

        [TestMethod]
        public void GivenNullStringBuilder_WhenCheckedWithNullConditionalLength_ThenResultIsFalse()
        {
            StringBuilder? missingStringBuilder = null;

            var lengthIsZero = missingStringBuilder?.Length == 0;

            Assert.IsFalse(lengthIsZero);
        }

        [TestMethod]
        public void GivenOnlySpaces_WhenChecked_ThenNotEmptyButWhiteSpace()
        {
            var blankStringBuilder = new StringBuilder("   ");

            var isWhiteSpace = string.IsNullOrWhiteSpace(blankStringBuilder.ToString());

            Assert.AreEqual(3, blankStringBuilder.Length);
            Assert.IsTrue(isWhiteSpace);
        }

        [TestMethod]
        public void GivenFilledStringBuilder_WhenCleared_ThenLengthIsZeroAndCapacityStays()
        {
            var reusedStringBuilder = new StringBuilder(100);
            reusedStringBuilder.Append("example string value");

            reusedStringBuilder.Clear();

            Assert.AreEqual(0, reusedStringBuilder.Length);
            Assert.AreEqual(100, reusedStringBuilder.Capacity);
        }

        [TestMethod]
        public void GivenFilledStringBuilder_WhenLengthSetToZero_ThenCapacityStays()
        {
            var reusedStringBuilder = new StringBuilder(100);
            reusedStringBuilder.Append("example string value");

            reusedStringBuilder.Length = 0;

            Assert.AreEqual(0, reusedStringBuilder.Length);
            Assert.AreEqual(100, reusedStringBuilder.Capacity);
        }
    }
}
