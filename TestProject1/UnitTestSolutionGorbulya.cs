using NUnit.Framework;

namespace Program.Tests
{
    [TestFixture]
    public class SolutionGorbulyaReverseTests
    {
        [Test]
        [TestCase(123, 321)]
        [TestCase(-123, -321)]
        [TestCase(120, 21)]
        [TestCase(0, 0)]
        [TestCase(5, 5)]
        [TestCase(-7, -7)]
        public void Execute_StandardCases_ReturnsCorrect(int x, int expected)
        {
            int result = SolutionGorbulya.Execute(x);
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        [TestCase(1534236469, 0)]
        [TestCase(2147483647, 0)]
        [TestCase(-2147483648, 0)]
        [TestCase(214748365, 0)]
        public void Execute_Overflow_ReturnsZero(int x, int expected)
        {
            int result = SolutionGorbulya.Execute(x);
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void Execute_NearBoundary_Works()
        {
            Assert.That(
                SolutionGorbulya.Execute(1463847412),
                Is.EqualTo(2147483641)
            );

            Assert.That(
                SolutionGorbulya.Execute(-2147483412),
                Is.EqualTo(-2143847412)
            );
        }
    }
}