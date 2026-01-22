using Program;
namespace TestProject1;

public class UnitTestProjectMaker
{
    [Test]
    public void Test()
    {
        Role manager = new Manager();
        
        Student programmer = new Klochkov(manager.ChooseLang()); //выбирает одно из значений enum lang (уже прописан)
    }
}