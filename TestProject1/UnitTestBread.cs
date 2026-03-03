using Program;

namespace TestProject1
{
    [TestFixture]
    public class BreadTests
    {
        [Test]
        public void Constructor_ShouldInitializeProperties()
        {
            string type = "White";
            int calories = 200;
            string material = "Wheat";
            int width = 30;
            int weight = 500;
            Bread bread = new Bread(type, calories, material, width, weight);
            Assert.AreEqual(type, bread.Type);
            Assert.AreEqual(calories, bread.Calories);
            Assert.AreEqual(material, bread.material);
            Assert.AreEqual(width, bread.width);
            Assert.AreEqual(weight, bread.weight);
        }

        [Test]
        public void Take_ShouldReturnExpectedString()
        {
            Bread bread = new Bread("White", 200, "Wheat", 30, 500);
            string result = bread.Take();
            Assert.AreEqual("Bread taken", result);
        }

        [Test]
        public void SliceCount_ShouldReturnCorrectNumber()
        {
            Bread bread = new Bread("White", 200, "Wheat", 30, 500);
            int slices = bread.SliceCount(5);
            Assert.AreEqual(5, slices);
        }

        [Test]
        public void SliceCount_WithZeroOrNegative_ShouldReturnZero()
        {
            Bread bread = new Bread("White", 200, "Wheat", 30, 500);
            int slicesZero = bread.SliceCount(0);
            int slicesNegative = bread.SliceCount(-3);
            Assert.AreEqual(0, slicesZero);
            Assert.AreEqual(0, slicesNegative);
        }
    }
}