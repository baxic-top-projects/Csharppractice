using NUnit.Framework;
using Program;

namespace TestProject1
{
    [TestFixture]
    public class TvTests
    {
        [Test]
        public void Stand_ShouldReturnZero()
        {
            var tv = new Tv();
            int result = tv.Stand();
            Assert.AreEqual(0, result);
        }

        [Test]
        public void NumIslands_SingleIslandExample_ReturnsOne()
        {
            char[][] grid =
            {
                new[] {'1','1','1','1','0'},
                new[] {'1','1','0','1','0'},
                new[] {'1','1','0','0','0'},
                new[] {'0','0','0','0','0'}
            };

            var tv = new Tv();
            int result = tv.NumIslands(grid);

            Assert.AreEqual(1, result);
        }

        [Test]
        public void NumIslands_MultipleIslandsExample_ReturnsThree()
        {
            char[][] grid =
            {
                new[] {'1','1','0','0','0'},
                new[] {'1','1','0','0','0'},
                new[] {'0','0','1','0','0'},
                new[] {'0','0','0','1','1'}
            };

            var tv = new Tv();
            int result = tv.NumIslands(grid);

            Assert.AreEqual(3, result);
        }

        [Test]
        public void NumIslands_EmptyWater_ReturnsZero()
        {
            char[][] grid =
            {
                new[] {'0','0','0'},
                new[] {'0','0','0'}
            };

            var tv = new Tv();
            int result = tv.NumIslands(grid);

            Assert.AreEqual(0, result);
        }
    }
}

