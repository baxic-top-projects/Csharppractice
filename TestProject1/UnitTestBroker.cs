using Program;

namespace TestProject1
{
    [TestFixture]
    public class BrokerTests
    {
        private Broker _broker;
        
        [Test]
        public void Setup()
        {
            _broker = new Broker();
        }
        
        [Test]
        public void ComputeArea_WithOverlappingRectangles_ReturnsTotalArea()
        {
            int result = _broker.ComputeArea(-3, 0, 3, 4, 0, -1, 9, 2);
            Assert.AreEqual(45, result);
        }
        
        [Test]
        public void ComputeArea_WithIdenticalRectangles_ReturnsArea()
        {
            int result = _broker.ComputeArea(-2, -2, 2, 2, -2, -2, 2, 2);
            Assert.AreEqual(16, result);
        }
        
        [Test]
        public void ComputeArea_WithNoOverlap_ReturnsSumOfAreas()
        {
            int result = _broker.ComputeArea(0, 0, 1, 1, 2, 2, 3, 3);
            Assert.AreEqual(2, result);
        }
    }
}