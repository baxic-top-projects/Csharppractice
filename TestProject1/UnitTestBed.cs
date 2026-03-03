using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestBed
{
    [Test]
    public void Constructor_SetsProperties()
    {
        var bed = new Bed("Wood", 200, 150);
        Assert.That(bed.material, Is.EqualTo("Wood"));
        Assert.That(bed.width, Is.EqualTo(200));
        Assert.That(bed.weight, Is.EqualTo(150));
    }

    [Test]
    public void Take_ReturnsD() => 
        Assert.That(new Bed("", 0, 0).Take(), Is.EqualTo("d"));

    [TestCase(200, ExpectedResult = true)]
    [TestCase(180, ExpectedResult = false)]
    [TestCase(150, ExpectedResult = false)]
    public bool IsComfortable_ReturnsCorrectResult(int size) => 
        new Bed("", 0, 0).IsComfortable(size);

    [TestCase(123, ExpectedResult = 321)]
    [TestCase(5, ExpectedResult = 5)]
    [TestCase(int.MaxValue, ExpectedResult = 8)]
    public int CalculateSleepHours_ReturnsExpected(int hours) => 
        new Bed("", 0, 0).CalculateSleepHours(hours);
}