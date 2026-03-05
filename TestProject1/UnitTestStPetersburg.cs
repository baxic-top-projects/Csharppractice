using System.Linq;
using Program;
namespace TestProject1;


public class StPetersburgTests
{
    private StPetersburg _stPetersburg;
    
    [Test]
    public void Setup()
    {
        _stPetersburg = new StPetersburg();
    }
    
    [Test]
    public void Exists_NumberInArray_ReturnsTrue()
    {
        var numbers = new[] { 7, 8, 9, 10, 11, 12 };
        
        foreach (var number in numbers)
        {
            Assert.IsTrue(_stPetersburg.Exists(number));
        }
    }
    
    [Test]
    public void Exists_NumberNotInArray_ReturnsFalse()
    {
        var numbers = new[] { 1, 2, 3, 4, 5, 6, 13, 14, 15 };
        
        foreach (var number in numbers)
        {
            Assert.IsFalse(_stPetersburg.Exists(number));
        }
    }
    
    [Test]
    public void DrawBridge_Three_ReturnsCorrectBridges()
    {
        var result = _stPetersburg.DrawBridge(3);

        var expected = new List<string>
        {
            "[[[]]]", "[[][]]", "[[]][]", "[][[]]", "[][][]"
        };
    }
}

