using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;


[JsonObject(MemberSerialization.OptIn)]
public class Order
{
    [JsonProperty("id")]
    [JsonRequired]
    public int Id {get; set; }
    
    [JsonProperty("products")]
    public List<Object> Products {get; set;}
    
    [JsonProperty("client_email")]
    [JsonRequired]
    public string ClientEmail { get; set; }
    
    [JsonProperty("order_date")]
    public DateOnly OrderDate { get; set; }
}