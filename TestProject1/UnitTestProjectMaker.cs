using Program;
namespace TestProject1;

public class UnitTestProjectMaker
{
    [Test]
    public void Test()
    {
        IHuman manager = new Manager();
        Student programmer = new Klochkov(Manager.ChooseLang()); //выбирает одно из значений enum lang (уже прописан)
    }
}