using System.ComponentModel.DataAnnotations.Schema;
using ProductManagmentSystem.Models.CustomAttributes;

namespace ProductManagmentSystem.Models
{
    public class Account
    {
        [UniqueUserName(ErrorMessage = "UserName Must Be Unique")]
        public string UserName { get; set; }
        public string Password { get; set; }
        public int UserId { get; set; }
        public virtual User User { get; set; }
    }
}
