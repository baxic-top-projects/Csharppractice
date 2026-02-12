using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Program;

namespace TestProject1;

public class UnitTestSolutionGorbulya
{
    private SolutionGorbulya _solution;

    [SetUp]
    public void Setup()
    {
        _solution = new SolutionGorbulya();
    }

    [Test]
    public void GenerateParenthesis_WhenNIs1_ReturnsSinglePair()
    {
        // Arrange
        int n = 1;
        var expected = new List<string> { "()" };

        // Act
        var result = _solution.GenerateParenthesis(n);

        // Assert
        Assert.That(result, Is.EquivalentTo(expected));
    }

    [Test]
    public void GenerateParenthesis_WhenNIs2_ReturnsTwoCombinations()
    {
        // Arrange
        int n = 2;
        var expected = new List<string> { "(())", "()()" };

        // Act
        var result = _solution.GenerateParenthesis(n);

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result, Is.EquivalentTo(expected));
    }

    [Test]
    public void GenerateParenthesis_WhenNIs3_ReturnsFiveCombinations()
    {
        // Arrange
        int n = 3;
        var expected = new List<string>
        {
            "((()))", 
            "(()())", 
            "(())()", 
            "()(())", 
            "()()()" 
        };

        // Act
        var result = _solution.GenerateParenthesis(n);

        // Assert
        Assert.That(result.Count, Is.EqualTo(5));
        Assert.That(result, Is.EquivalentTo(expected));
    }

    [Test]
    public void GenerateParenthesis_WhenNIs4_ReturnsFourteenCombinations()
    {
        // Arrange
        int n = 4;

        // Act
        var result = _solution.GenerateParenthesis(n);

        // Assert
        Assert.That(result.Count, Is.EqualTo(14));
    }

    [Test]
    public void GenerateParenthesis_WhenNIs0_ReturnsListWithEmptyString()
    {
        // Arrange
        int n = 0;

        // Act
        var result = _solution.GenerateParenthesis(n);

        // Assert - ожидаем список с одной пустой строкой
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0], Is.EqualTo(""));
    }

    [Test]
    public void GenerateParenthesis_AllResultsAreValidParentheses()
    {
        // Arrange
        int n = 5;

        // Act
        var result = _solution.GenerateParenthesis(n);

        // Assert
        foreach (var combination in result)
        {
            Assert.That(IsValidParenthesis(combination), Is.True);
        }
    }

    [Test]
    public void GenerateParenthesis_NoDuplicateCombinations()
    {
        // Arrange
        int n = 4;

        // Act
        var result = _solution.GenerateParenthesis(n);
        var distinctResults = new HashSet<string>(result);

        // Assert
        Assert.That(distinctResults.Count, Is.EqualTo(result.Count));
    }

    [Test]
    public void GenerateParenthesis_WhenNIs8_Returns1430Combinations()
    {
        // Arrange
        int n = 8;

        // Act
        var result = _solution.GenerateParenthesis(n);

        // Assert
        Assert.That(result.Count, Is.EqualTo(1430));
    }

    [Test]
    public void GenerateParenthesis_AllCombinationsHaveCorrectLength()
    {
        // Arrange
        int n = 6;

        // Act
        var result = _solution.GenerateParenthesis(n);

        // Assert
        foreach (var combination in result)
        {
            Assert.That(combination.Length, Is.EqualTo(n * 2));
        }
    }

    [Test]
    public void GenerateParenthesis_AllCombinationsHaveEqualNumberOfParentheses()
    {
        // Arrange
        int n = 4;

        // Act
        var result = _solution.GenerateParenthesis(n);

        // Assert
        foreach (var combination in result)
        {
            int openCount = combination.Count(c => c == '(');
            int closeCount = combination.Count(c => c == ')');
            
            Assert.That(openCount, Is.EqualTo(n));
            Assert.That(closeCount, Is.EqualTo(n));
        }
    }

    [Test]
    public void GenerateParenthesis_ValidatesCatalanNumbers()
    {
        // Arrange & Act & Assert
        Assert.That(_solution.GenerateParenthesis(1).Count, Is.EqualTo(1));   // C1 = 1
        Assert.That(_solution.GenerateParenthesis(2).Count, Is.EqualTo(2));   // C2 = 2
        Assert.That(_solution.GenerateParenthesis(3).Count, Is.EqualTo(5));   // C3 = 5
        Assert.That(_solution.GenerateParenthesis(4).Count, Is.EqualTo(14));  // C4 = 14
        Assert.That(_solution.GenerateParenthesis(5).Count, Is.EqualTo(42));  // C5 = 42
    }

    // Вспомогательный метод для проверки корректности скобочной последовательности
    private bool IsValidParenthesis(string s)
    {
        int balance = 0;
        foreach (char c in s)
        {
            if (c == '(')
                balance++;
            else if (c == ')')
                balance--;
            
            if (balance < 0)
                return false;
        }
        return balance == 0;
    }

    [Test]
    public void GenerateParenthesis_WhenNIsNegative_ReturnsEmptyList()
    {
        // Arrange
        int n = -1;

        // Act
        var result = _solution.GenerateParenthesis(n);

        // Assert - возвращается пустой список
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(0));
        Assert.That(result, Is.Empty); // альтернативная проверка
    }

    [Test]
    [TestCase(1, 1)]
    [TestCase(2, 2)]
    [TestCase(3, 5)]
    [TestCase(4, 14)]
    [TestCase(5, 42)]
    public void GenerateParenthesis_ParameterizedTests(int n, int expectedCount)
    {
        // Act
        var result = _solution.GenerateParenthesis(n);

        // Assert
        Assert.That(result.Count, Is.EqualTo(expectedCount));
    }
}