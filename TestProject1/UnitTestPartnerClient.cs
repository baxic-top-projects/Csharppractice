using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject5;

[TestFixture]
public class PartnerClientTests
{
    [Test]
    public void Serialize_NewPartnerClient_GeneratesPartnerCode()
    {
        // Arrange
        var partner = new PartnerClient();
        partner.CompanyName = "OOO Delta";
        partner.AgreementNumber = "AG-2024-001";
        partner.DiscountPercent = 15;
        partner.SecretKey = "supersecret123";
        partner.PartnerSince = DateTime.UtcNow;
        partner.Status = PartnerStatus.Active;

        // Act
        var json = JsonConvert.SerializeObject(partner);
        var encrypted = SimpleBase64Encode(json);

        File.WriteAllText("partner_client.dat", encrypted);

        // Assert
        var decrypted = SimpleBase64Decode(encrypted);
        var deserialized = JsonConvert.DeserializeObject<PartnerClient>(decrypted);
        
        Assert.Multiple(() =>
        {
            Assert.That(deserialized.PartnerCode, Is.Not.Empty);
            Assert.That(deserialized.CompanyName, Is.EqualTo("OOO Delta"));
            Assert.That(deserialized.AgreementNumber, Is.EqualTo("AG-2024-001"));
            Assert.That(deserialized.DiscountPercent, Is.EqualTo(15));
            Assert.That(deserialized.SecretKey, Is.Null);
            Assert.That(deserialized.Status, Is.EqualTo(PartnerStatus.Active));
        });
    }

    [Test]
    public void Serialize_PartnerClientWithoutAgreement_StillWorks()
    {
        // Arrange
        var partner = new PartnerClient();
        partner.CompanyName = "IP Sidorov";
        partner.DiscountPercent = 5;
        partner.Status = PartnerStatus.New;
        // AgreementNumber not set

        // Act
        var json = JsonConvert.SerializeObject(partner);
        var encrypted = SimpleBase64Encode(json);

        // Assert
        var decrypted = SimpleBase64Decode(encrypted);
        var deserialized = JsonConvert.DeserializeObject<PartnerClient>(decrypted);
        
        Assert.That(deserialized.AgreementNumber, Is.Null);
        Assert.That(deserialized.CompanyName, Is.EqualTo("IP Sidorov"));
        Assert.That(deserialized.PartnerCode, Is.Not.Null);
    }

    private static string SimpleBase64Encode(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        return Convert.ToBase64String(bytes);
    }

    private static string SimpleBase64Decode(string encoded)
    {
        var bytes = Convert.FromBase64String(encoded);
        return Encoding.UTF8.GetString(bytes);
    }
}