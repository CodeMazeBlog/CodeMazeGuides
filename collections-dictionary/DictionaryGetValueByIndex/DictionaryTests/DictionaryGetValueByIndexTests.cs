using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DictionaryTests
{
    [TestClass]
    public class DictionaryGetValueByIndexTests
    {
        private static Dictionary<string, string> CreateCapitals() => new()
        {
            {"Turkey", "Ankara"},
            {"UK", "London"},
            {"USA", "Washington"}
        };

        [TestMethod]
        public void GivenDictionary_WhenAccessedByIndex_ThenReturnElement()
        {
            var capitals = CreateCapitals();

            var element = capitals.ElementAt(2);

            Assert.AreEqual("USA", element.Key);
        }

        [TestMethod]
        public void GivenDictionary_WhenAccessedByIndex_ThenReturnElementValue()
        {
            var capitals = CreateCapitals();

            var element = capitals.ElementAt(2);

            Assert.AreEqual(capitals["USA"], element.Value);
        }

        [TestMethod]
        public void GivenDictionary_WhenIndexIsOutOfRange_ThenElementAtThrows()
        {
            var capitals = CreateCapitals();

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => capitals.ElementAt(5));
        }

        [TestMethod]
        public void GivenDictionary_WhenIndexIsOutOfRange_ThenElementAtOrDefaultReturnsDefault()
        {
            var capitals = CreateCapitals();

            var element = capitals.ElementAtOrDefault(5);

            Assert.AreEqual(default, element);
        }

        [TestMethod]
        public void GivenDictionary_WhenKeyIsMissing_ThenIndexerThrows()
        {
            var capitals = CreateCapitals();

            Assert.ThrowsExactly<KeyNotFoundException>(() => capitals["France"]);
        }

        [TestMethod]
        public void GivenOrderedDictionary_WhenAccessedByIndex_ThenReturnElement()
        {
            var orderedCapitals = new OrderedDictionary<string, string>(CreateCapitals());

            var element = orderedCapitals.GetAt(2);

            Assert.AreEqual("USA", element.Key);
            Assert.AreEqual("Washington", element.Value);
        }

        [TestMethod]
        public void GivenOrderedDictionary_WhenItemRemovedAndAdded_ThenNewItemGoesToTheEnd()
        {
            var orderedCapitals = new OrderedDictionary<string, string>
            {
                {"Turkey", "Ankara"},
                {"UK", "London"},
                {"USA", "Washington"}
            };

            orderedCapitals.Remove("Turkey");
            orderedCapitals.Add("Germany", "Berlin");

            Assert.AreEqual("UK", orderedCapitals.GetAt(0).Key);
            Assert.AreEqual("Germany", orderedCapitals.GetAt(2).Key);
            Assert.AreEqual(1, orderedCapitals.IndexOf("USA"));
        }
    }
}
