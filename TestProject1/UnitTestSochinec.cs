using Program;

namespace TestProject1;

public class UnitTestSochinec
{
    [Test]
    public void Sochinec_Constructor_ShouldSetNameFromList()
    {
        var instance = new Sochinec();
        Assert.IsNotNull(instance.Name);
        Assert.IsTrue(Sochinec.SochinskieImena.Contains(instance.Name));
    }
}