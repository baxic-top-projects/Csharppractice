using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;

public class PremiumClient
{
    [JsonProperty("premium_id")]
    public string PremiumId { get; set; }
    
    [JsonProperty("full_name")]
    [JsonRequired]
    public string FullName { get; set; }
    
    [JsonProperty("membership_level")]
    [JsonConverter(typeof(StringEnumConverter))]
    public MembershipLevel Level { get; set; }
    
    [JsonProperty("subscription_date")]
    public DateTime SubscriptionDate { get; set; }
    
    [JsonProperty("monthly_fee")]
    public decimal MonthlyFee { get; set; }
    
    [JsonIgnore]
    public string CreditCardNumber { get; set; }
    
    [JsonProperty("bonus_points")]
    public int BonusPoints { get; set; }
}

public enum MembershipLevel
{
    Basic,
    Silver,
    Gold,
    Platinum
}