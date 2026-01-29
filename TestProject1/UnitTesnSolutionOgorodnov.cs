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

    public class Ogorodnov
    {
        public bool IsValid(string s)
        {
            var stack = new System.Collections.Generic.Stack<char>();
            
            foreach (var c in s)
            {
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                else
                {
                    if (stack.Count == 0) return false;
                    
                    var top = stack.Pop();
                    if ((c == ')' && top != '(') ||
                        (c == ']' && top != '[') ||
                        (c == '}' && top != '{'))
                    {
                        return false;
                    }
                }
            }
            
            return stack.Count == 0;
        }

        public static string Walk()
        {
            return "walking";
        }

        public string Run()
        {
            return "running";
        }
    }
}