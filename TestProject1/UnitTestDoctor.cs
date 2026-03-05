namespace TestProject1;

public class UnitTestDoctor
{
    private Program.Doctor _doctor;
    
    [SetUp]
    public void Setup()
    {
        _doctor = new Program.Doctor();
    }

    [Test]
    public void Test_Doctor_Works()
    {
        var result = _doctor.Works();
        Assert.AreEqual("Doctor", result);
    }

    [Test]
    public void Test_ClimbStairs_WithOneStep_ReturnsOne()
    {
        // Arrange
        int steps = 1;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        Assert.AreEqual(1, result);
    }

    [Test]
    public void Test_ClimbStairs_WithTwoSteps_ReturnsTwo()
    {
        // Arrange
        int steps = 2;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        Assert.AreEqual(2, result);
    }

    [Test]
    public void Test_ClimbStairs_WithThreeSteps_ReturnsThree()
    {
        // Arrange
        int steps = 3;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        Assert.AreEqual(3, result);
    }

    [Test]
    public void Test_ClimbStairs_WithFourSteps_ReturnsFive()
    {
        // Arrange
        int steps = 4;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        Assert.AreEqual(5, result);
    }

    [Test]
    public void Test_ClimbStairs_WithFiveSteps_ReturnsEight()
    {
        // Arrange
        int steps = 5;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        Assert.AreEqual(8, result);
    }

    [Test]
    public void Test_ClimbStairs_WithSixSteps_ReturnsThirteen()
    {
        // Arrange
        int steps = 6;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        Assert.AreEqual(13, result);
    }

    [Test]
    public void Test_ClimbStairs_WithSevenSteps_ReturnsTwentyOne()
    {
        // Arrange
        int steps = 7;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        Assert.AreEqual(21, result);
    }

    [Test]
    public void Test_ClimbStairs_WithEightSteps_ReturnsThirtyFour()
    {
        // Arrange
        int steps = 8;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        Assert.AreEqual(34, result);
    }

    [Test]
    public void Test_ClimbStairs_WithNineSteps_ReturnsFiftyFive()
    {
        // Arrange
        int steps = 9;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        Assert.AreEqual(55, result);
    }

    [Test]
    public void Test_ClimbStairs_WithTenSteps_ReturnsEightyNine()
    {
        // Arrange
        int steps = 10;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        int expected = 89;
        Assert.AreEqual(expected, result);
    }

    [Test]
    public void Test_ClimbStairs_WithZeroSteps_ReturnsZero()
    {
        // Arrange
        int steps = 0;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Test_ClimbStairs_WithNegativeSteps_ReturnsZero()
    {
        // Arrange
        int steps = -5;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Test_ClimbStairs_WithFifteenSteps_ReturnsCorrectValue()
    {
        // Arrange
        int steps = 15;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        Assert.AreEqual(987, result);
    }

    [Test]
    public void Test_ClimbStairs_WithTwentySteps_ReturnsCorrectValue()
    {
        // Arrange
        int steps = 20;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        Assert.AreEqual(10946, result);
    }

    [Test]
    public void Test_ClimbStairs_WithThirtySteps_ReturnsCorrectValue()
    {
        // Arrange
        int steps = 30;
        
        // Act
        int result = _doctor.ClimbStairs(steps);
        
        // Assert
        Assert.AreEqual(1346269, result);
    }
}