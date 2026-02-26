using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestClientPiter
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var order = new ClientPiter();
        order.Number = 101;
        order.Phone = "+79991234567";
        order.InternalComment = "test comment";
        order.CustomerName = "Test Customer";
        order.Priority = Levels.High;

        var json = JsonConvert.SerializeObject(order);
        var encrypted = Encrypt(json);

        File.WriteAllText("order.json", encrypted);
    }

    private static string Encrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }
}