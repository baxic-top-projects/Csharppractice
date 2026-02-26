using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program
{
    [JsonObject(MemberSerialization.OptIn)]
    public class ClientAzumi
    {
        [JsonProperty("product_id")] public int Id { get; set; }

        [JsonProperty("name")] public string Name { get; set; }

        [JsonProperty("supplier_email")]
        [JsonRequired]
        public string SupplierEmail { get; set; }

        [JsonIgnore] public string InternalStockInfo { get; set; }
        
        [JsonProperty("price")] public decimal Price { get; set; }
    }
}