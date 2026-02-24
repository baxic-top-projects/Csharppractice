using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;

public enum UserRole
{
    Admin,
    Manager,
    User,
    Guest
}

[JsonObject(MemberSerialization.OptIn)]
public class IvanClient
{
    [JsonProperty("client_id")]
    public int Id { get; set; }

    [JsonProperty("client_name")]
    public string Name { get; set; }

    [JsonProperty("contact_email")]
    [JsonRequired]
    public string Email { get; set; }

    [JsonIgnore]
    public string SecretKey { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public UserRole Role { get; set; }
}