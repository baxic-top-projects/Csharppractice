using Program;

namespace TestProject1;

public class UnitTestKstovo
{
    [Test]
    public void IzmNaselenieTest()
    {
       
        Kstovo gorod  = new Kstovo();
        int delta = 100;

       
        gorod.IzmNaselenie(delta);

     
        Assert.AreEqual(delta, gorod.Naselenie);
    }
    [Test]
    public void IzmPloshadTest()
    {
       
        Kstovo gorod = new Kstovo();
        int delta = 59;

        
        gorod.IzmPloshad(delta);

       
        Assert.AreEqual(delta, gorod.Ploshad);
    }
    [Test]
    public void ConstructorTest()
    {
        // Arrange
        string nazvanie = "Кстово";
        int naselenie = 1000;
        int ploshad = 59;

        // Act
        Kstovo gorod = new Kstovo(nazvanie, naselenie, ploshad);

        // Assert
        Assert.AreEqual(nazvanie, gorod.Nazwa);
        Assert.AreEqual(naselenie, gorod.Naselenie);
        Assert.AreEqual(ploshad, gorod.Ploshad);
    }
}