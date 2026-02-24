using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;


[JsonObject(MemberSerialization.OptIn)]
public class Order
{
<<<<<<< HEAD

    [JsonObject(MemberSerialization.OptIn)]
    public class Order
    {
        [JsonProperty("order_id")] public int Id { get; set; }

        [JsonProperty("product_name")] public string ProductName { get; set; }

        [JsonProperty("customer_email")]
        [JsonRequired]
        public string CustomerEmail { get; set; }

        [JsonIgnore] public string InternalNotes { get; set; }
        
        [JsonProperty("total_amount")] public decimal TotalAmount { get; set; }
    }

  
}

=======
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
>>>>>>> 8faa4cdd203cf2228f263cfe990cb610dee5c4cd
