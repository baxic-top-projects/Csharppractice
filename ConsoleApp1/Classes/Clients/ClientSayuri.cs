using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;

[JsonObject(MemberSerialization.OptIn)]
    
public class ClientSayuri
{
    [JsonProperty("id")]
    public int Id {get; set; }
    
    [JsonProperty("full_name")]
    public string Name { get; set; }
    
    [JsonProperty("email_address")]
    [JsonRequired]
    public string Email { get; set; }
    
    [JsonIgnore]
    public string Password { get; set; }
    
    [JsonConverter(typeof(StringEnumConverter))]
    public Role Role { get; set; }
}