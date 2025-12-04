using System.Text.Json.Serialization;

namespace WebappWithEntity.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Login { get; set; }
        [JsonIgnore]
        public string Password { get; set; }
        public byte Age { get; set; }
    }
}
