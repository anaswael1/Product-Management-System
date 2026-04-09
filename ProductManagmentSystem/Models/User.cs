using ProductManagmentSystem.Models.CustomAttributes;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProductManagmentSystem.Models
{
    public abstract class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [UniqueEmail]
        [EmailAddress(ErrorMessage = "Please enter a Valid Email")]
        public string Email { get; set; }
        [JsonIgnore]
        public virtual Account Account { get; set; }

    }
}
