using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;

public enum OrderPriority
{
    Low,
    Medium,
    High,
    Urgent
}

[JsonObject(MemberSerialization.OptIn)]
public class ShopOrder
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
    public OrderPriority Priority { get; set; }
}