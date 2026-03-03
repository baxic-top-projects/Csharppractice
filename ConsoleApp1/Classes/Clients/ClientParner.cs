using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;

[JsonObject(MemberSerialization.OptOut)]
public class ClientParner
{
    [JsonProperty("partner_code")]
    public string PartnerCode { get; private set; }

    [JsonProperty("company_name")]
    [JsonRequired]
    public string CompanyName { get; set; }

    [JsonProperty("agreement_number")]
    public string AgreementNumber { get; set; }

    [JsonProperty("discount_percent")]
    public int DiscountPercent { get; set; }

    [JsonIgnore]
    public string? SecretKey { get; set; }

    [JsonProperty("partner_since")]
    public DateTime PartnerSince { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    [JsonProperty("status")]
    public PartnerStatus Status { get; set; }

    public ClientParner()
    {
        PartnerCode = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
    }
}

public enum PartnerStatus
{
    New,
    Active,
    Suspended,
    Terminated
}