using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestOleg
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var oleg = new OlegClient();
        oleg.Id = 1;
        oleg.Email = "email@example.net";
        oleg.Password = "password";
        oleg.Name = "name";
        oleg.Solution = new Solution();

        var json = JsonConvert.SerializeObject(oleg);
        var encrypted = Encrypt(json);

        File.WriteAllText("secure.json", encrypted);
    }

    [Test]
    public void ReverseWords_Test()
    {
        var oleg = new OlegClient();
        oleg.Solution = new Solution();
        
        var result = oleg.Solution.ReverseWords("  hello   world  ");
        Assert.That(result, Is.EqualTo("world hello"));
    }

    private static string Encrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }
}
