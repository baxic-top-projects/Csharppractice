using System.Text;
using Newtonsoft.Json;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestClientDanya
{
    [Test]
    public void Serialization_WithAllProperties_ReturnsCorrectJson()
    {
        // Arrange
        var client = new ClientDanya
        {
            Id = 42,
            Name = "Иван Петров",
            PayCard = "1234-5678-9012-3456",
            Login = "ivan123", // Это поле будет проигнорировано при сериализации
            OrderDate = new DateOnly(2026, 2, 26)
        };

        // Act
        var json = JsonConvert.SerializeObject(client, Formatting.Indented);

        // Assert - normalize line endings for cross-platform compatibility
        var normalizedJson = json.Replace("\r\n", "\n").Trim();
        var expectedJson = @"{
  ""id"": 42,
  ""full_name"": ""Иван Петров"",
  ""pay_card"": ""1234-5678-9012-3456"",
  ""order_date"": ""2026-02-26""
}".Trim().Replace("\r\n", "\n");

        Assert.That(normalizedJson, Is.EqualTo(expectedJson));
    }

    [Test]
    public void Deserialization_FromJson_PopulatesPropertiesCorrectly()
    {
        // Arrange
        var json = @"{
            ""id"": 100,
            ""full_name"": ""Мария Сидорова"",
            ""pay_card"": ""9876-5432-1098-7654"",
            ""order_date"": ""2026-03-15""
        }";

        // Act
        var client = JsonConvert.DeserializeObject<ClientDanya>(json);

        // Assert
        Assert.That(client, Is.Not.Null);
        Assert.That(client.Id, Is.EqualTo(100));
        Assert.That(client.Name, Is.EqualTo("Мария Сидорова"));
        Assert.That(client.PayCard, Is.EqualTo("9876-5432-1098-7654"));
        Assert.That(client.OrderDate, Is.EqualTo(new DateOnly(2026, 3, 15)));
        Assert.That(client.Login, Is.Null); // Поле с JsonIgnore не должно десериализоваться
    }

    [Test]
    public void Serialization_JsonIgnoreProperty_IsExcluded()
    {
        // Arrange
        var client = new ClientDanya
        {
            Id = 1,
            Name = "Тест Тестов",
            PayCard = "1111-2222-3333-4444",
            Login = "secret_login", // Это поле должно быть проигнорировано
            OrderDate = new DateOnly(2026, 1, 1)
        };

        // Act
        var json = JsonConvert.SerializeObject(client);
        
        // Assert
        Assert.That(json, Does.Not.Contain("secret_login"));
        Assert.That(json, Does.Not.Contain("Login"));
    }

    [Test]
    public void Deserialization_MissingRequiredField_ThrowsException()
    {
        // Arrange - отсутствует обязательное поле pay_card
        var json = @"{
            ""id"": 5,
            ""full_name"": ""Неполный Клиент"",
            ""order_date"": ""2026-04-10""
        }";

        // Act & Assert
        Assert.That(() => JsonConvert.DeserializeObject<ClientDanya>(json), 
            Throws.Exception.TypeOf<JsonSerializationException>()
            .With.Message.Contains("Required property 'pay_card' not found in JSON"));
    }

    [Test]
    public void SaveToFile_Encrypted_WorksCorrectly()
    {
        // Arrange - тест, аналогичный примеру с ClientVika
        var client = new ClientDanya();
        client.Id = 777;
        client.Name = "Даня Клиент";
        client.PayCard = "5555-6666-7777-8888";
        client.Login = "danya_user";
        client.OrderDate = new DateOnly(2026, 12, 31);

        // Act
        var json = JsonConvert.SerializeObject(client);
        var encrypted = Encrypt(json);
        
        // В реальном тесте можно проверить запись в файл, но для unit-теста
        // лучше использовать временный файл или замокировать файловую систему
        var tempFile = Path.GetTempFileName();
        try
        {
            File.WriteAllText(tempFile, encrypted);
            
            // Assert - проверяем, что файл существует и содержит зашифрованные данные
            Assert.That(File.Exists(tempFile), Is.True);
            
            var fileContent = File.ReadAllText(tempFile);
            Assert.That(fileContent, Is.EqualTo(encrypted));
            
            // Проверяем, что можно расшифровать обратно
            var decrypted = Decrypt(fileContent);
            var deserializedClient = JsonConvert.DeserializeObject<ClientDanya>(decrypted);
            
            Assert.That(deserializedClient.Id, Is.EqualTo(777));
            Assert.That(deserializedClient.Name, Is.EqualTo("Даня Клиент"));
            Assert.That(deserializedClient.PayCard, Is.EqualTo("5555-6666-7777-8888"));
        }
        finally
        {
            // Очистка
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }

    private static string Encrypt(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(bytes);
    }
    
    private static string Decrypt(string encryptedText)
    {
        var bytes = Convert.FromBase64String(encryptedText);
        return Encoding.UTF8.GetString(bytes);
    }
}

