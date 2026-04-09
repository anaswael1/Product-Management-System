using System.ComponentModel.DataAnnotations;

namespace ProductManagmentSystem.Models.ViewModels
{
    public class UserWithAccount
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [EmailAddress(ErrorMessage = "Please enter a Valid Email")]
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public decimal Balance { get; set; }
        //public string UserName { get; set; }
        //public string Password { get; set; }
    }
}
