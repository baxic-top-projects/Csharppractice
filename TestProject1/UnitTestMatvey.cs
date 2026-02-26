using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestMatvey
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var matvey = new ClientMatvey();
        matvey.Id = 1;
        matvey.Email = "email@example.net";
        matvey.Password = "password";
        matvey.Name = "name";

        var json = JsonConvert.SerializeObject(matvey);
        var encrypted = Encrypt(json);

        File.WriteAllText("secure.json", encrypted);
    }

    private static string Encrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }
}
