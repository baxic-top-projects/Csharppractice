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
    public void Test_BananaGun()
    {
        Item bananaGun = new BananaGun("metal", 5, 3);
        string result = bananaGun.Take();
        Assert.AreEqual("banana gun takenX﹏X", result);
    }

    [Test]
    public void Test_BananaGun_BubbleSort()
    {
        BananaGun bananaGun = new BananaGun("plastic", 4, 2);
        int[] nums = { 5, 3, 8, 1, 2 };
        bananaGun.BubbleSort(nums);
        Assert.AreEqual(new int[] { 1, 2, 3, 5, 8 }, nums);
    }

    [Test]
    public void Test_BananaGun_BinarySearch()
    {
        BananaGun bananaGun = new BananaGun("wood", 3, 1);
        int[] nums = { 1, 2, 3, 5, 8 };
        int result = bananaGun.BinarySearch(nums, 5);
        Assert.AreEqual(3, result);
    }

    [Test]
    public void Test_PortaLGun()
    {
        Item portalgun = new PortaLGun("Metal", 30, 20);
        var a1 = portalgun.Take();
        Assert.AreEqual("67", a1);
    }
}


