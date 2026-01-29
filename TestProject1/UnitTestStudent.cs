using System.Diagnostics;
using Program;
namespace TestProject1;

public class Students
{
    Program.Object obj0 = new Table();
    Program.Object obj1 = new Chair();
    Program.Object obj2 = new Computer();
    
    [Test]
    public void Test_Gorbulya()
    {   
        Student gar = new Gorbulya(this.obj0, this.obj1, this.obj2);
        gar.Run();
    }
    
    [Test]
    public void Test_Nizam()
    {
        Student gar = new Nizam();
        gar.Run();
    }
    
    [Test]
    public void Test_Rusova()
    {
        Rusova gar = new Rusova(this.obj0, this.obj1, this.obj2);
        Assert.AreEqual(false, gar.IsValid("fgd"));
    }
    
    [Test]
    public void Test_Sharov()
    {
        Student gar = new Sharov(this.obj0, this.obj1, this.obj2);
        gar.Run();
    }
    [Test]
    public void Test_Ogorodnov()
    {
        Ogorodnov.Walk();  
    }

    [Test]
    public void Test_Dosaev()
    {
        Dosaev gar = new Dosaev(this.obj0, this.obj1, this.obj2);
        Assert.AreEqual(false, gar.IsValid("sliva"));
    }
}