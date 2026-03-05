using Program;

namespace TestProject1;

[TestFixture]
public class SmartphoneTests
{
    [Test]
    public void Constructor_SetsProperties()
    {
        var phone = new Smartphone("Plastic", 75, 180);
        Assert.That(phone.material, Is.EqualTo("Plastic"));
        Assert.That(phone.width, Is.EqualTo(75));
        Assert.That(phone.weight, Is.EqualTo(180));
    }

    [Test]
    public void Take_ReturnsD() => 
        Assert.That(new Smartphone("", 0, 0).Take(), Is.EqualTo("d"));

    [TestCase(12, ExpectedResult = true)]
    [TestCase(0, ExpectedResult = false)]
    public bool HasCamera_ReturnsCorrectResult(int megapixels) => 
        new Smartphone("", 0, 0).HasCamera(megapixels);

    [TestCase(123, ExpectedResult = 321)]
    [TestCase(5, ExpectedResult = 5)]
    [TestCase(int.MaxValue, ExpectedResult = 24)]
    public int CalculateBatteryLife_ReturnsExpected(int hours) => 
        new Smartphone("", 0, 0).CalculateBatteryLife(hours);
}