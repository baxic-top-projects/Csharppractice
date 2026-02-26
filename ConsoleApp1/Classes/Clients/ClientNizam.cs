using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;

[JsonObject(MemberSerialization.OptIn)]
public class ClientNizam
{
    [JsonProperty("id")]
        
    public int Id { get; set; }

    [JsonProperty("full_name")]
    public string Name { get; set; }

    [JsonProperty("email_address")]
    [JsonRequired]
    public string Email { get; set; }

    [JsonIgnore]
    public string Password { get; set; }

    [JsonProperty("role")]
    [JsonConverter(typeof(StringEnumConverter))]
    public Role Role { get; set; }
}
