using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestOrder
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var order = new Order();
        order.Id = 1;
        order.CustomerEmail = "NOTBUK@example.net";
       order.TotalAmount = 1999;
        order.ProductName = "Laptop";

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