    public class NizhnyNovgorodTests
using NUnit.Framework;
using Program;

namespace TestProject1
{
    public class NizhnyNovgorodTests
    {
        private NizhnyNovgorod _city;

        [SetUp]
        public void Setup()
        {
            _city = new NizhnyNovgorod();
        }

        [Test]
        public void FractionToDecimal_SimpleHalf()
        {
            var result = _city.FractionToDecimal(1, 2);
            Assert.AreEqual("0.5", result);
        }

        [Test]
        public void FractionToDecimal_WholeNumber()
        {
            var result = _city.FractionToDecimal(2, 1);
            Assert.AreEqual("2", result);
        }

        [Test]
        public void FractionToDecimal_RepeatingFraction()
        {
            var result = _city.FractionToDecimal(4, 333);
            Assert.AreEqual("0.(012)", result);
        }

        [Test]
        public void FractionToDecimal_NegativeResult()
        {
            var result = _city.FractionToDecimal(-50, 8);
            Assert.AreEqual("-6.25", result);
        }

        [Test]
        public void FractionToDecimal_ZeroNumerator()
        {
            var result = _city.FractionToDecimal(0, 5);
            Assert.AreEqual("0", result);
        }

        [Test]
        public void FractionToDecimal_DenominatorZero_ReturnsEmptyString()
        {
            var result = _city.FractionToDecimal(5, 0);
            Assert.AreEqual(string.Empty, result);
        }
    }
}
