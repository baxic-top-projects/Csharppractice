using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;
    public enum Role { Admin, User, Guest }

    [JsonObject(MemberSerialization.OptIn)]
    public class Client
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("full_name")]
        public string Name { get; set; }

        [JsonProperty("email_address")]
        [JsonRequired]
        public string Email { get; set; }

        [JsonIgnore]
        public string Password { get; set; }

        [JsonProperty("role")]
        [JsonConverter(typeof(StringEnumConverter))]
        public Role Role { get; set; }

        public Client() { }
        public Client(int id, string name, string email, string password, Role role)
        {
            Id = id;
            Name = name;
            Email = email;
            Password = password;
            Role = role;
        }
    }
