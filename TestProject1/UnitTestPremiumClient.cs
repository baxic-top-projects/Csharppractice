using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class ClientPremiumTests
{
    [Test]
    public void Serialize_PremiumClient_JsonHasCorrectFormat()
    {
        // Arrange
        var premiumClient = new ClientPremium();
        premiumClient.PremiumId = "PR-2024-001";
        premiumClient.FullName = "Alexander Volkov";
        premiumClient.Level = MembershipLevel.Platinum;
        premiumClient.SubscriptionDate = new DateTime(2024, 1, 15);
        premiumClient.MonthlyFee = 99.99m;
        premiumClient.CreditCardNumber = "4111-1111-1111-1111";
        premiumClient.BonusPoints = 1500;

        // Act
        var json = JsonConvert.SerializeObject(premiumClient);
        var encrypted = EncodeToBase64(json);

        File.WriteAllText("premium_client.json", encrypted);

        // Assert
        var decrypted = DecodeFromBase64(encrypted);
        var deserialized = JsonConvert.DeserializeObject<ClientPremium>(decrypted);
        
        Assert.Multiple(() =>
        {
            Assert.That(deserialized.PremiumId, Is.EqualTo("PR-2024-001"));
            Assert.That(deserialized.FullName, Is.EqualTo("Alexander Volkov"));
            Assert.That(deserialized.Level, Is.EqualTo(MembershipLevel.Platinum));
            Assert.That(deserialized.SubscriptionDate, Is.EqualTo(new DateTime(2024, 1, 15)));
            Assert.That(deserialized.MonthlyFee, Is.EqualTo(99.99m));
            Assert.That(deserialized.CreditCardNumber, Is.Null);
            Assert.That(deserialized.BonusPoints, Is.EqualTo(1500));
        });
    }

    [Test]
    public void Serialize_PremiumClientWithoutOptionalFields_WorksCorrectly()
    {
        // Arrange
        var premiumClient = new ClientPremium();
        premiumClient.PremiumId = "PR-2024-002";
        premiumClient.FullName = "Elena Sokolova";
        premiumClient.Level = MembershipLevel.Basic;
        premiumClient.SubscriptionDate = DateTime.Today;
        // MonthlyFee not set
        // BonusPoints not set

        // Act
        var json = JsonConvert.SerializeObject(premiumClient);
        var encrypted = EncodeToBase64(json);

        File.WriteAllText("premium_client_basic.json", encrypted);

        // Assert
        var decrypted = DecodeFromBase64(encrypted);
        var deserialized = JsonConvert.DeserializeObject<ClientPremium>(decrypted);
        
        Assert.That(deserialized.MonthlyFee, Is.EqualTo(0m));
        Assert.That(deserialized.BonusPoints, Is.EqualTo(0));
        Assert.That(deserialized.FullName, Is.EqualTo("Elena Sokolova"));
    }

    private static string EncodeToBase64(string input)
    {
        var bytes = Encoding.UTF8.GetBytes(input);
        return Convert.ToBase64String(bytes);
    }

    private static string DecodeFromBase64(string input)
    {
        var bytes = Convert.FromBase64String(input);
        return Encoding.UTF8.GetString(bytes);
    }
}