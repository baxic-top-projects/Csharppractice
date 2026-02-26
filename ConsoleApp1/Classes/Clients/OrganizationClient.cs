using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;

[JsonObject(MemberSerialization.OptIn)]
public class OrganizationClient
{
    [JsonProperty("org_id")]
    public int OrganizationId { get; set; }
    
    [JsonProperty("org_name")]
    [JsonRequired]
    public string OrganizationName { get; set; }
    
    [JsonProperty("contact_person")]
    public string ContactPerson { get; set; }
    
    [JsonProperty("phone_number")]
    public string Phone { get; set; }
    
    [JsonIgnore]
    public string InternalNotes { get; set; }
    
    [JsonConverter(typeof(StringEnumConverter))]
    public OrganizationType Type { get; set; }
}

public enum OrganizationType
{
    LLC,
    Corporation,
    NonProfit,
    Government
}