    using Program;
namespace TestProject1
{
    [TestFixture]
    public class CityTests
    {
        private Mogilev.City city;

        [SetUp]
        public void Setup()
        {
            city = new Mogilev.City();
        }

        [Test]
        public void CheckBracketsValidExpressionReturnsTrue()
        {
            string input = "{[()]}";
            Assert.IsTrue(city.CheckBrackets(input));
        }

        [Test]
        public void CheckBracketsInvalidExpressionReturnsFalse()
        {
            string input = "{[(])}";
            Assert.IsFalse(city.CheckBrackets(input));
        }

        [Test]
        public void CheckBracketsIncompletePairsReturnsFalse()
        {
            string input = "{[(";
            Assert.IsFalse(city.CheckBrackets(input));
        }
    }
}