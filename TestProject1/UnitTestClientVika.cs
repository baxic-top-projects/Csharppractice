using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestClientVika
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var clientvika = new ClientVika();
        clientvika.Id = 1;
        clientvika.Email = "email@example.net";
        clientvika.Password = "password";
        clientvika.Name = "name";

        var json = JsonConvert.SerializeObject(clientvika);
        var encrypted = Encrypt(json);

        File.WriteAllText("secure.json", encrypted);
    }

    private static string Encrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }
}