using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace TestProject1
{
    [TestFixture]
    public class SolutionTests
    {
        [Test]
        public void Test_SubsetsWithDup_Example1()
        {
            Solution obj = new Solution();
            int[] nums = { 1, 2, 2 };
            var res = obj.SubsetsWithDup(nums);
            
            // Проверка количества подмножеств для [1,2,2] -> их должно быть 6
            Assert.AreEqual(6, res.Count);
        }

        [Test]
        public void Test_SubsetsWithDup_Example2()
        {
            Solution obj = new Solution();
            int[] nums = { 0 };
            var res = obj.SubsetsWithDup(nums);
            
            // Проверка количества подмножеств для [0] -> их должно быть 2
            Assert.AreEqual(2, res.Count);
        }
    }
}