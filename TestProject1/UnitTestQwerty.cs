using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestQwerty
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var qwerty = new ClientSayuri();
        qwerty.Id = 2;
        qwerty.Email = "qwerty@2013.net";
        qwerty.Password = "67676767";
        qwerty.Name = "Qwerty";

        var json = JsonConvert.SerializeObject(qwerty);
        var encrypted = Encrypt(json);

        File.WriteAllText("secure.json", encrypted);
    }

    private static string Encrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }
}