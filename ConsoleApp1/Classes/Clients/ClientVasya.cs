using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;


[JsonObject(MemberSerialization.OptIn)] 
public class ClientVasya
{ 
        [JsonProperty("order_id")] 
        public int Id { get; set; }

        [JsonProperty("product_name")]
        public List<Object> Products { get; set; }

        [JsonProperty("customer_email")]
        [JsonRequired]
        public string ClientEmail { get; set; }
        
        [JsonProperty("order_date")]
        [JsonRequired]
        public DateOnly OrderDate { get; set; }
}


