using Microsoft.VisualStudio.TestTools.UnitTesting;
using SumUpArrayElements;
using System;

namespace Tests
{
    [TestClass]
    public class Tests
    {
        private readonly SumArrayElements _sumArrayElements = new();
        private readonly int[] _sourceArray = new int[] { 3, 4, 8, 1, 6, 2 };

        [TestMethod]
        public void GivenASourceArray_WhenUsingTheForLoopMethod_ThenReturnTheSumOfTheElements()
        {
            var result = _sumArrayElements.ForLoop(_sourceArray);

            Assert.AreEqual(24, result);
        }

        [TestMethod]
        public void GivenASouceArray_WhenUsingTheForeachLoopMethod_ThenReturnTheSumOfTheElements()
        {
            var result = _sumArrayElements.ForeachLoop(_sourceArray);

            Assert.AreEqual(24, result);
        }

        [TestMethod]
        public void GivenASouceArray_WhenUsingArrayForEachMethod_ThenReturnTheSumOfTheElements()
        {
            var result = _sumArrayElements.ArrayForEach(_sourceArray);

            Assert.AreEqual(24, result);
        }

        [TestMethod]
        public void GivenASourceArray_WhenUsingEnumerableSumMethod_ThenReturnTheSumOfTheElements()
        {
            var result = _sumArrayElements.EnumerableSum(_sourceArray);

            Assert.AreEqual(24, result);
        }

        [TestMethod]
        public void GivenASourceArray_WhenUsingTheArraySumMethod_ThenReturnTheSumOfTheElements()
        {
            var result = _sumArrayElements.ArraySum(_sourceArray);

            Assert.AreEqual(24, result);
        }

        [TestMethod]
        public void GivenASourceArray_WhenUsingAggregateMethod_ThenReturnTheSumOfTheElements()
        {
            var result = _sumArrayElements.Aggregate(_sourceArray);

            Assert.AreEqual(24, result);
        }

        [TestMethod]
        public void GivenASumAboveIntMaxValue_WhenUsingTheForLoopMethod_ThenWrapAroundToANegativeNumber()
        {
            int[] largeValues = [int.MaxValue, 1];

            var result = _sumArrayElements.ForLoop(largeValues);

            Assert.AreEqual(int.MinValue, result);
        }

        [TestMethod]
        public void GivenAnEmptyArray_WhenUsingTheAggregateMethod_ThenThrowInvalidOperationException()
        {
            Assert.ThrowsExactly<InvalidOperationException>(() => _sumArrayElements.Aggregate([]));
        }

        [TestMethod]
        public void GivenASumAboveIntMaxValue_WhenUsingTheArraySumMethod_ThenThrowOverflowException()
        {
            int[] largeValues = [int.MaxValue, 1];

            Assert.ThrowsExactly<OverflowException>(() => _sumArrayElements.ArraySum(largeValues));
        }

        [TestMethod]
        public void GivenASumAboveIntMaxValue_WhenUsingTheSumAsLongMethod_ThenReturnTheSumOfTheElements()
        {
            int[] largeValues = [int.MaxValue, 1];

            var result = _sumArrayElements.SumAsLong(largeValues);

            Assert.AreEqual(2_147_483_648L, result);
        }
    }
}