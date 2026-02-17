using NUnit.Framework;
using System;
using Program;

namespace TestProject1;

[TestFixture]
public class SeloMolochnoeTests
{
    [Test]
    public void ConstructorTest()
    {
        // Arrange
        string nazvanie = "Молочное";
        int naselenie = 67;
        double ploshad = 5.5;

        // Act
        SeloMolochnoe selo = new SeloMolochnoe(nazvanie, naselenie, ploshad);

        // Assert
        Assert.AreEqual(nazvanie, selo.Nazvanie);
        Assert.AreEqual(naselenie, selo.Naselenie);
        Assert.AreEqual(ploshad, selo.Ploshad);
    }

    [Test]
    public void DefaultConstructorTest()
    {
        // Act
        SeloMolochnoe selo = new SeloMolochnoe();

        // Assert
        Assert.IsNull(selo.Nazvanie);
        Assert.AreEqual(0, selo.Naselenie);
        Assert.AreEqual(0, selo.Ploshad);
    }

    

    [Test]
    public void IzmNaselenieTest()
    {
        // Arrange
        SeloMolochnoe selo = new SeloMolochnoe();
        int delta = 100;

        // Act
        selo.IzmNaselenie(delta);

        // Assert
        Assert.AreEqual(delta, selo.Naselenie);
    }

    [Test]
    public void IzmNaselenieNegativeTest()
    {
        // Arrange
        SeloMolochnoe selo = new SeloMolochnoe();
        int delta = -100;

        // Act
        selo.IzmNaselenie(delta);

        // Assert
        Assert.AreEqual(0, selo.Naselenie);
    }

    [Test]
    public void IzmPloshadTest()
    {
        // Arrange
        SeloMolochnoe selo = new SeloMolochnoe();
        double delta = 5.5;

        // Act
        selo.IzmPloshad(delta);

        // Assert
        Assert.AreEqual(delta, selo.Ploshad);
    }

    [Test]
    public void IzmPloshadNegativeTest()
    {
        // Arrange
        SeloMolochnoe selo = new SeloMolochnoe();
        double delta = -5.5;

        // Act
        selo.IzmPloshad(delta);

        // Assert
        Assert.AreEqual(0, selo.Ploshad);
    }
}