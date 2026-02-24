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

        var json = JsonConvert.SerializeObject(oleg);
        var encrypted = Encrypt(json);

        File.WriteAllText("secure.json", encrypted);
    }

    private static string Encrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }
}
