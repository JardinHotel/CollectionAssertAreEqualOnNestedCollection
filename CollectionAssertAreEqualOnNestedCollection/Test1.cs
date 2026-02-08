namespace CollectionAssertAreEqualOnNestedCollection
{
    [TestClass]
    public sealed class NestedCollection_Tests
    {
        [TestMethod]
        public void CollectionAssertAreEqual_NestedCollection_WithGoodMessage()
        {
            CollectionAssert.AreEqual(new[] { "1", "2222", "3" }, new[] { "1", "2225", "3" });
        }
    }
}
