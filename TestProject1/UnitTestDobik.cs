using Program;
namespace TestProject1
{
    [TestFixture]
    public class DobikTests
    {
        [Test]
        public void Exist_ShouldReturnExpectedString()
        {
            var dobik = new Dobik();
            Assert.AreEqual("tam chop vnutri", dobik.Exist());
        }
        [Test]
        public void Execute_ShouldReverseNumber()
        {
            Assert.AreEqual(123, Dobik.Execute(321));
            Assert.AreEqual(-123, Dobik.Execute(-321));
            Assert.AreEqual(0, Dobik.Execute(int.MaxValue));
            Assert.AreEqual(0, Dobik.Execute(int.MinValue));
        }
        [Test]
        public void ExecuteLong_ShouldReverseLong()
        {
            Assert.AreEqual(123L, Dobik.ExecuteLong(321));
            Assert.AreEqual(-123L, Dobik.ExecuteLong(-321));
            Assert.AreEqual(0L, Dobik.ExecuteLong(long.MaxValue));
            Assert.AreEqual(0L, Dobik.ExecuteLong(long.MinValue));
        }
        [Test]
        public void DigitCount_ShouldCountDigits()
        {
            Assert.AreEqual(3, Dobik.DigitCount(123));
            Assert.AreEqual(1, Dobik.DigitCount(0));
            Assert.AreEqual(4, Dobik.DigitCount(-1234));
        }
        [Test]
        public void IsPalindrome_ShouldIdentifyPalindromes()
        {
            Assert.IsTrue(Dobik.IsPalindrome(121));
            Assert.IsFalse(Dobik.IsPalindrome(123));
            Assert.IsTrue(Dobik.IsPalindrome(0));
            Assert.IsTrue(Dobik.IsPalindrome(-121));
        }
        [Test]
        public void DescribeAndCompute_ShouldReturnCorrectString()
        {
            string description = new Dobik().DescribeAndCompute(121);
            Assert.IsTrue(description.Contains("Value: 121"));
            Assert.IsTrue(description.Contains("Reversed: 121"));
            Assert.IsTrue(description.Contains("IsPalindrome: True"));
        }
        [Test]
        public void ExecuteString_ShouldParseAndReverse()
        {
            Assert.AreEqual(123, Dobik.Execute("321"));
            Assert.AreEqual(0, Dobik.Execute("not a number"));
        }
        [Test]
        public void Log_ShouldWriteMessage()
        {
            Dobik.Log("Test message");
            Assert.Pass("Log method executed");
        }
        [Test]
        public void DoubleExecute_ShouldReturnDoubleResult()
        {
            int result = Dobik.DoubleExecute(123);
            Assert.AreEqual(246, result);
            Assert.Throws<OverflowException>(() => Dobik.DoubleExecute(int.MaxValue));
        }
        [Test]
        public void SafeDivide_ShouldDivideCorrectly()
        {
            Assert.AreEqual(2, Dobik.SafeDivide(10, 5));
            Assert.AreEqual(0, Dobik.SafeDivide(10, 0));
        }
    }
}