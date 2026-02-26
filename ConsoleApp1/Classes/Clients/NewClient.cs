using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;

public class NewClient
{
    [JsonProperty("user_id")]
    public int UserId { get; set; }
    
    [JsonProperty("username")]
    [JsonRequired]
    public string Username { get; set; }
    
    [JsonProperty("contact_email")]
    public string ContactEmail { get; set; }
    
    [JsonIgnore]
    public string TempPassword { get; set; }
    
    [JsonConverter(typeof(StringEnumConverter))]
    public UserStatus Status { get; set; }
}

public enum UserStatus
{
    Active,
    Inactive,
    Pending
}