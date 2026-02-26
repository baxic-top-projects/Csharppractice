using System.Text;
using Newtonsoft.Json;
using Program;
using Object = Program.Object;

namespace TestProject1;

[TestFixture]
public class UnitTestOrder
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var order = new ClientVasya();
        order.Id = 1;
        order.ClientEmail = "NOTBUK@example.net";
        order.Products = new List<Object>() { new Candle(), new Phone() };

        var json = JsonConvert.SerializeObject(order);
        var encrypted = Encrypt(json);

        File.WriteAllText("secure.json", encrypted);
    }
    private static string Encrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }
}