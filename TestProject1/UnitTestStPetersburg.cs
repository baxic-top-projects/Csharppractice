using System.Linq;

namespace Program.Tests;

[TestClass]
public class StPetersburgTests
{
    private StPetersburg _stPetersburg;
    
    [TestInitialize]
    public void Setup()
    {
        _stPetersburg = new StPetersburg();
    }
    
    [TestMethod]
    public void Exists_NumberInArray_ReturnsTrue()
    {
        var numbers = new[] { 7, 8, 9, 10, 11, 12 };
        
        foreach (var number in numbers)
        {
            Assert.IsTrue(_stPetersburg.Exists(number));
        }
    }
    
    [TestMethod]
    public void Exists_NumberNotInArray_ReturnsFalse()
    {
        var numbers = new[] { 1, 2, 3, 4, 5, 6, 13, 14, 15 };
        
        foreach (var number in numbers)
        {
            Assert.IsFalse(_stPetersburg.Exists(number));
        }
    }
    
    [TestMethod]
    public void DrawBridge_Three_ReturnsCorrectBridges()
    {
        var result = _stPetersburg.DrawBridge(3);
        
        var expected = new List<string> 
        { 
            "[[[]]]", "[[][]]", "[[]][]", "[][[]]", "[][][]" 
        }
    }
}