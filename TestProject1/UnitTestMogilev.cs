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

        [Test]
        public void ShowInfoPrintsExpectedOutput()
        {
            // Перехватываем вывод
            var sw = new StringWriter();
            Console.SetOut(sw);

            city.ResidentName = "Ivan";
            city.Landmark = "Monument";
            city.River = "Dnepr";
            city.Park = "Central Park";

            city.ShowInfo();

            var output = sw.ToString();

            Assert.IsTrue(output.Contains("=== Могилёв ==="));
            Assert.IsTrue(output.Contains("Житель: Ivan"));
            Assert.IsTrue(output.Contains("Объекты: Monument, Dnepr, Central Park"));
            Assert.IsTrue(output.Contains("=============="));
        }

        [Test]
        public void WalkInCityPrintsWalkMessage()
        {
            var sw = new StringWriter();
            Console.SetOut(sw);

            city.ResidentName = "Alex";

            city.WalkInCity();

            var output = sw.ToString();

            Assert.IsTrue(output.Contains("Alex гуляет по улицам Могилёва"));
            Assert.IsTrue(output.Contains("Прогулка завершена успешно"));
        }
    }
}