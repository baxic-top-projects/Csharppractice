using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class OrganizationClientTests
{
    [Test]
    public void Serialize_FullOrganization_ReturnsAllFields()
    {
        // Arrange
        var orgClient = new OrganizationClient();
        orgClient.OrganizationId = 5001;
        orgClient.OrganizationName = "Tech Solutions LLC";
        orgClient.ContactPerson = "Ivan Petrov";
        orgClient.Phone = "+7 (495) 123-45-67";
        orgClient.InternalNotes = "VIP client, discount 10%";
        orgClient.Type = OrganizationType.LLC;

        // Act
        var json = JsonConvert.SerializeObject(orgClient, Formatting.Indented);
        var encrypted = Base64Encode(json);

        File.WriteAllText("organization.dat", encrypted);

        // Assert
        var decrypted = Base64Decode(encrypted);
        var deserialized = JsonConvert.DeserializeObject<OrganizationClient>(decrypted);
        
        Assert.Multiple(() =>
        {
            Assert.That(deserialized.OrganizationId, Is.EqualTo(5001));
            Assert.That(deserialized.OrganizationName, Is.EqualTo("Tech Solutions LLC"));
            Assert.That(deserialized.ContactPerson, Is.EqualTo("Ivan Petrov"));
            Assert.That(deserialized.Phone, Is.EqualTo("+7 (495) 123-45-67"));
            Assert.That(deserialized.InternalNotes, Is.Null);
            Assert.That(deserialized.Type, Is.EqualTo(OrganizationType.LLC));
        });
    }

    private static string Base64Encode(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        return Convert.ToBase64String(bytes);
    }

    private static string Base64Decode(string encoded)
    {
        var bytes = Convert.FromBase64String(encoded);
        return Encoding.UTF8.GetString(bytes);
    }
}