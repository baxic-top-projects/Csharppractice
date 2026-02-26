using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestProduct
{
    [Test]
    public void Exist_ReturnsExpectedString()
    {
        var product = new ClientAzumi();
        product.Id = 101;
        product.Name = "Ноутбук ASUS";
        product.SupplierEmail = "supplier@example.com";
        product.Price = 54999.99m;
        product.InternalStockInfo = "Только для внутреннего использования";

        var json = JsonConvert.SerializeObject(product);
        var encrypted = Encrypt(json);

        File.WriteAllText("product.json", encrypted);
    }
    
    private static string Encrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }
}