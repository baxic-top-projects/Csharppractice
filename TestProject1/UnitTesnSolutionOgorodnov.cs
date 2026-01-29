using Program ;
using System;
using NUnit.Framework;

namespace TestProject1
{
    public class OgorodnovTests
    {
        [Test]
        public void Test_IsValid_ValidBrackets()
        {
            Ogorodnov obj = new Ogorodnov();
            var res = obj.IsValid("()");
            Assert.IsTrue(res);
        }

        [Test]
        public void Test_IsValid_InvalidBrackets()
        {
            Ogorodnov obj = new Ogorodnov();
            var res = obj.IsValid("(]");
            Assert.IsFalse(res);
        }

        [Test]
        public void Test_Walk()
        {
            var res = Ogorodnov.Walk();
            Assert.AreEqual("walking", res);
        }

        [Test]
        public void Test_Run()
        {
            Ogorodnov obj = new Ogorodnov();
            var res = obj.Run();
            Assert.AreEqual("running", res);
        }
    }
}