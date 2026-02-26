using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;



[JsonObject(MemberSerialization.OptIn)]
public class ClientPiter
{
    [JsonProperty("order_number")]
    public int Number { get; set; }

    [JsonProperty("customer_name")]
    public string CustomerName { get; set; }

    [JsonProperty("customer_phone")]
    [JsonRequired]
    public string Phone { get; set; }

    [JsonIgnore]
    public string InternalComment { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public Levels Priority { get; set; }
}