using Program;

namespace TestProject1;

[TestFixture]
public class VenterevaTests
{
    private Ventereva _ventereva;
    
    [SetUp]
    public void Setup()
    {
        _ventereva = new Ventereva();
    }
    
    [Test]
    public void Run_ShouldReturnVentereva()
    {
        // Act
        var result = _ventereva.Run();
        
        // Assert
        Assert.AreEqual("Ventereva", result);
    }
    
    [Test]
    public void LongestCommonPrefix_NullArray_ReturnsEmptyString()
    {
        // Act
        var result = _ventereva.LongestCommonPrefix(null);
        
        // Assert
        Assert.AreEqual("", result);
    }
    
    [Test]
    public void LongestCommonPrefix_EmptyArray_ReturnsEmptyString()
    {
        // Arrange
        string[] emptyArray = Array.Empty<string>();
        
        // Act
        var result = _ventereva.LongestCommonPrefix(emptyArray);
        
        // Assert
        Assert.AreEqual("", result);
    }
    
    [TestCase(new[] { "flower", "flow", "flight" }, "fl")]
    [TestCase(new[] { "dog", "racecar", "car" }, "")]
    [TestCase(new[] { "test", "test", "test" }, "test")]
    [TestCase(new[] { "abc", "abcd", "abcde" }, "abc")]
    [TestCase(new[] { "", "test" }, "")]
    public void LongestCommonPrefix_VariousCases_ReturnsExpected(
        string[] input, 
        string expected)
    {
        // Act
        var result = _ventereva.LongestCommonPrefix(input);
        
        // Assert
        Assert.AreEqual(expected, result);
    }
}