using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Program;

namespace TestProject1;

public class UnitTestInsertInterval
{
    [TestFixture]
    public class SolutionTests
    {
        [Test]
        public void Test_Insert_NoOverlap()
        {
            SolutionInsert solution = new SolutionInsert();
            int[][] intervals = new int[][] { new int[] { 1, 3 }, new int[] { 6, 9 } };
            int[] newInterval = new int[] { 2, 5 };
            int[][] result = solution.Insert(intervals, newInterval);
            Assert.That(result, Is.EqualTo(new int[][] { new int[] { 1, 5 }, new int[] { 6, 9 } }));
        }

        [Test]
        public void Test_Insert_Overlap()
        {
            SolutionInsert solution = new SolutionInsert();
            int[][] intervals = new int[][]
            {
                new int[] { 1, 2 }, new int[] { 3, 5 }, new int[] { 6, 7 }, new int[] { 8, 10 }, new int[] { 12, 16 }
            };
            int[] newInterval = new int[] { 4, 8 };
            int[][] result = solution.Insert(intervals, newInterval);
            Assert.That(result,
                Is.EqualTo(new int[][] { new int[] { 1, 2 }, new int[] { 3, 10 }, new int[] { 12, 16 } }));
        }

        [Test]
        public void Test_Insert_NewIntervalBeforeAll()
        {
            SolutionInsert solution = new SolutionInsert();
            int[][] intervals = new int[][]
                { new int[] { 3, 5 }, new int[] { 6, 7 }, new int[] { 8, 10 }, new int[] { 12, 16 } };
            int[] newInterval = new int[] { 1, 2 };
            int[][] result = solution.Insert(intervals, newInterval);
            Assert.That(result,
                Is.EqualTo(new int[][]
                {
                    new int[] { 1, 2 }, new int[] { 3, 5 }, new int[] { 6, 7 }, new int[] { 8, 10 },
                    new int[] { 12, 16 }
                }));
        }

        [Test]
        public void Test_Insert_NewIntervalAfterAll()
        {
            SolutionInsert solution = new SolutionInsert();
            int[][] intervals = new int[][]
                { new int[] { 1, 2 }, new int[] { 3, 5 }, new int[] { 6, 7 }, new int[] { 8, 10 } };
            int[] newInterval = new int[] { 12, 16 };
            int[][] result = solution.Insert(intervals, newInterval);

            Assert.That(result,
                Is.EqualTo(new int[][]
                {
                    new int[] { 1, 2 }, new int[] { 3, 5 }, new int[] { 6, 7 }, new int[] { 8, 10 },
                    new int[] { 12, 16 }
                }));
        }

        [Test]
        public void Test_Insert_EmptyIntervals()
        {
            SolutionInsert solution = new SolutionInsert();
            int[][] intervals = new int[][] { };
            int[] newInterval = new int[] { 1, 2 };
            int[][] result = solution.Insert(intervals, newInterval);
            Assert.That(result, Is.EqualTo(new int[][] { new int[] { 1, 2 } }));
        }
    }
}


