using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;

[JsonObject(MemberSerialization.OptIn)]
public class ClientGrib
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
    public UserRole Role { get; set; }
    
    [JsonProperty("mushroom_type")]
    public string MushroomType { get; set; }
    
    [JsonProperty("is_edible")]
    public bool IsEdible { get; set; }
}