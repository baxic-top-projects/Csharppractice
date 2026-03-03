using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestGlasses
{
    private Glasses _glasses;
    
    [SetUp]
    public void Setup()
    {
        _glasses = new Glasses("Пластик", 140, 30, -2.5, "Прозрачный");
    }

    [Test]
    public void Constructor_SetsPropertiesCorrectly()
    {
        var info = _glasses.GetGlassesInfo();
        Assert.That(info, Is.EqualTo("Очки: материал - Пластик, ширина - 140 мм, вес - 30 г, диоптрии - -2,5, цвет линз - Прозрачный"));
    }

    [Test]
    public void Methods_ReturnCorrectStrings()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_glasses.Take(), Is.EqualTo("Очки взяты"));
            Assert.That(_glasses.PutOn(), Is.EqualTo("Очки надеты"));
            Assert.That(_glasses.TakeOff(), Is.EqualTo("Очки сняты"));
            Assert.That(_glasses.Clean(), Is.EqualTo("Очки протерты"));
            Assert.That(_glasses.AdjustTemples(), Is.EqualTo("Дужки отрегулированы"));
        });
    }

    [Test]
    public void Inheritance_WorksCorrectly()
    {
        Assert.IsInstanceOf<Item>(_glasses);
    }
}