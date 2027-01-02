using DictionaryInCsharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DictionaryInCsharpTest
{
    [TestClass]
    public class DictionaryInCsharpTest
    {
        Dictionary<int, Product> productsDict = new Dictionary<int, Product>()
        {
            { 0, new Product() { ProductId = 111, ProductName = "Table" }},
            { 1, new Product() { ProductId = 112, ProductName = "Chair" }},
            { 2, new Product() { ProductId = 113, ProductName = "TV" }},
        };

        [TestMethod]
        public void WhenCreatingEmptyDictionary_ThenReturnsEmptyDictionary()
        {
            var result = Program.CreateDictionary();

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result, typeof(Dictionary<int, Product>));
        }

        [TestMethod]
        public void GivenEmptyDictionary_WhenAddingToDictionary_ThenReturnsPopulatedDictionary()
        {
            var productsDict = new Dictionary<int, Product>();

            var result = Program.AddToDictionary(productsDict);

            Assert.IsTrue(result.Count > 0);
            Assert.IsInstanceOfType(result, typeof(Dictionary<int, Product>));
        }

        [TestMethod]
        public void GivenNewKey_WhenAddingToDictionary_ThenAddsElementToDictionary()
        {
            var productsDict = new Dictionary<int, Product>();

            var result = Program.AddToDictionary(productsDict);

            Assert.IsTrue(result.Count == 4);
            Assert.AreEqual(114, result[3].ProductId);
            Assert.AreEqual("Lamp", result[3].ProductName);
        }

        [TestMethod]
        public void GivenDictionaryWithData_WhenRetrievingAnExistingKey_ThenGetsTheValue()
        {
            var result = Program.RetrieveDictionaryElements(productsDict);

            Assert.IsNotNull(result);
            Assert.AreEqual(112, result.ProductId);
            Assert.AreEqual("Chair", result.ProductName);
        }

        [TestMethod]
        public void GivenDictionaryWithData_WhenUpdatingDictionary_ThenReturnsUpdatedDictionary()
        {
            var result = Program.UpdateDictionary(productsDict);

            Assert.AreEqual(110, result[0].ProductId);
            Assert.AreEqual("Desk", result[0].ProductName);
        }

        [TestMethod]
        public void GivenDictionaryWithData_WhenDeletingElement_ThenRemovesElement()
        {
            var result = Program.DeleteDictionaryElements(productsDict);

            Assert.IsTrue(result.Count == 2);
            Assert.IsInstanceOfType(result, typeof(Dictionary<int, Product>));
        }

        [TestMethod]
        public void GivenDictionaryWithData_WhenClearingDictionary_ThenReturnsZeroNumberOfElements()
        {
            var result = Program.ClearDictionary(productsDict);

            Assert.IsTrue(result == 0);
        }

        [TestMethod]
        public void GivenMissingKey_WhenReadingWithIndexer_ThenThrowsKeyNotFoundException()
        {
            Assert.ThrowsExactly<KeyNotFoundException>(() => productsDict[10]);
        }

        [TestMethod]
        public void GivenMissingKey_WhenAssigningWithIndexer_ThenAddsElement()
        {
            productsDict[10] = new Product() { ProductId = 120, ProductName = "Shelf" };

            Assert.AreEqual(4, productsDict.Count);
        }

        [TestMethod]
        public void GivenStoredKeys_WhenRemovingInsideForeach_ThenDoesNotThrow()
        {
            foreach (var product in productsDict)
            {
                productsDict.Remove(product.Key);
            }

            Assert.AreEqual(0, productsDict.Count);
        }

        [TestMethod]
        public void GivenCaseInsensitiveDictionary_WhenReadingWithDifferentCase_ThenFindsValue()
        {
            var stock = Program.CreateCaseInsensitiveDictionary();

            Assert.AreEqual(4, stock["CHAIR"]);
        }
    }
}
