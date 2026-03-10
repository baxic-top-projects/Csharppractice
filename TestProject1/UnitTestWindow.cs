using ConsoleApp1.Classes;

namespace ConsoleApp1.Tests
{
    [TestClass]
    public class WindowTests
    {
        [TestMethod]
        public void FindTriplets_ShouldReturnCorrectTriplets()
        {
            // Arrange
            var window = new Window();
            int[] input = { -1, 0, 1, 2, -1, -4 };
            var expected = new List<IList<int>>
            {
                new List<int> { -1, -1, 2 },
                new List<int> { -1, 0, 1 }
            };

            // Act
            var result = window.FindTriplets(input);

            // Assert
            CollectionAssert.AreEquivalent(
                ConvertToListOfLists(result),
                ConvertToListOfLists(expected));
        }
        
        private List<List<int>> ConvertToListOfLists(IList<IList<int>> input)
        {
            var list = new List<List<int>>();
            foreach (var item in input)
            {
                list.Add(new List<int>(item));
            }
            return list;
        }
    }

    public class TestMethodAttribute : Attribute
    {
    }

    public class TestClassAttribute : Attribute
    {
    }
}