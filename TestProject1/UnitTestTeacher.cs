using Program;

namespace TestProject1
{
    [TestFixture]
    public class TeacherSolutionTests
    {
        private Teacher _teacher = new Teacher();
        private Teacher.Solution _solution;
        
        [Test]
        public void Setup()
        {
            _teacher = new Teacher();
            _solution = new Teacher.Solution();
        }
        
        [Test]
        public void Works_ReturnsTeacher()
        {
            string result = _teacher.Works();
            Assert.AreEqual("Teacher", result);
        }
        
        [Test]
        public void SingleNumber_Example1_Returns3()
        {
            int[] nums = { 2, 2, 3, 2 };
            int result = _solution.SingleNumber(nums);
            Assert.AreEqual(3, result);
        }
        
        [Test]
        public void SingleNumber_Example2_Returns99()
        {
            int[] nums = { 0, 1, 0, 1, 0, 1, 99 };
            int result = _solution.SingleNumber(nums);
            Assert.AreEqual(99, result);
        }
        
        [Test]
        public void SingleNumber_WithSingleElement_ReturnsThatElement()
        {
            int[] nums = { 5 };
            int result = _solution.SingleNumber(nums);
            Assert.AreEqual(5, result);
        }
        
        [Test]
        public void SingleNumber_WithNegativeNumbers_ReturnsCorrectValue()
        {
            int[] nums = { -2, -2, 1, -2, -5, 1, 1 };
            int result = _solution.SingleNumber(nums);
            Assert.AreEqual(-5, result);
        }
        
        [Test]
        public void SingleNumber_WithLargeNumbers_ReturnsCorrectValue()
        {
            int[] nums = { 1000, 2000, 1000, 2000, 1000, 2000, 3000 };
            int result = _solution.SingleNumber(nums);
            Assert.AreEqual(3000, result);
        }
        
        [Test]
        public void SingleNumber_WithAllElementsThreeTimesExceptOne_ReturnsSingle()
        {
            int[] nums = { 7, 3, 7, 7, 9, 3, 3 };
            int result = _solution.SingleNumber(nums);
            Assert.AreEqual(9, result);
        }
    }
}