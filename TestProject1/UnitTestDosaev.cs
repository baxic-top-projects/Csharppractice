using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Program;
using System.Diagnostics;
using System.Net;
using Program;
using NUnit.Framework;
using Program; // чтобы видеть SolutionDosaev из namespace Program

namespace  TestProject1;

public class SolutionDosaevTests
{
    [Test]
    public void Test_GrayCode_n2()
    {
        // Arrange
        var solver = new Pen("plastc", 2, 3);

        // Act
        var res = solver.GrayCode(2);

        // Assert
        var expected = new List<int> { 0, 1, 3, 2 };
        Assert.AreEqual(expected, res);
    }

    [Test]
    public void Test_GrayCode_n1()
    {
        // Arrange
        var solver = new Pen("plastc", 2, 3);

        // Act
        var res = solver.GrayCode(1);

        // Assert
        var expected = new List<int> { 0, 1 };
        Assert.AreEqual(expected, res);
    }
}


