using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;


[JsonObject(MemberSerialization.OptIn)]
public class ClientDanya
{
    [JsonProperty("id")]
    public int Id {get; set; }
    
    [JsonProperty("full_name")]
    public string Name { get; set; }
    
    [JsonProperty("pay_card")]
    [JsonRequired]
    public string PayCard { get; set; }
    
    [JsonIgnore]
    public string Login { get; set; }
    
    [JsonProperty("order_date")]
    public DateOnly OrderDate { get; set; }
}