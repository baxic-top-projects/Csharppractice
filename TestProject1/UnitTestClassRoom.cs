using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestClassRoom
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var room = new ClassRoom();

        string result = room.Exist();

        Assert.That(result, Is.EqualTo("bla bla bla"));
    }

    [Test]
    public void Execute_ReversesPositiveNumber()
    {
        int result = ClassRoom.Execute(123);

        Assert.That(result, Is.EqualTo(321));
    }

    [Test]
    public void Execute_ReversesNegativeNumber()
    {
        int result = ClassRoom.Execute(-123);

        Assert.That(result, Is.EqualTo(-321));
    }

    [Test]
    public void Execute_Overflow_ReturnsZero()
    {
        int result = ClassRoom.Execute(int.MaxValue);

        Assert.That(result, Is.EqualTo(0));
    }
}

