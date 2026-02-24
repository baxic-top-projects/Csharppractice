using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;


[JsonObject(MemberSerialization.OptIn)] 
public class Order
{ 
        [JsonProperty("order_id")] 
        public int Id { get; set; }

        [JsonProperty("product_name")]
        public string ProductName { get; set; }

        [JsonProperty("customer_email")]
        [JsonRequired]
        public string CustomerEmail { get; set; }

        [JsonIgnore]
        public string InternalNotes { get; set; }
        
        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; }
}


