using Program; 

namespace TestProject1
{
    public class MoscowTests
    {
        private Moscow moscow;

        [SetUp]
        public void Setup()
        {  
            moscow = new Moscow();
        }

        [Test]
        public void ExistsNumberInArrayReturnsTrue()
        {
            Assert.IsTrue(moscow.Exists(3));
        }

        [Test]
        public void ExistsNumberNotInArrayReturnsFalse()
        {
            Assert.IsFalse(moscow.Exists(99));
        }

        [Test]
        public void GenerateParenthesisNEquals1ReturnsExpected()
        {
            var result = moscow.GenerateParenthesis(1);
            var expected = new List<string> { "()" };
            CollectionAssert.AreEquivalent(expected, result);
        }

        [Test]
        public void GenerateParenthesisNEquals3ReturnsExpectedCount()
        {
            var result = moscow.GenerateParenthesis(3);
            Assert.AreEqual(5, result.Count);
            var expected = new List<string> { "((()))", "(()())", "(())()", "()(())", "()()()" };
            CollectionAssert.AreEquivalent(expected, result);
        }
    }
}