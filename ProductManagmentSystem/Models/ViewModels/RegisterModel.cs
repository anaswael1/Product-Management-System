using Microsoft.AspNetCore.Mvc;
using ProductManagmentSystem.Models.CustomAttributes;
using System.ComponentModel.DataAnnotations;

namespace ProductManagmentSystem.Models.ViewModels
{
    public class RegisterModel
    {
        public string Name { get; set; }
        [UniqueEmail]
        [EmailAddress(ErrorMessage = "Please enter a Valid Email")]
        public string Email { get; set; }
        [UniqueUserName(ErrorMessage = "UserName Must Be Unique")]
        public string UserName { get; set; }

        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[_#@$%^&*])[A-Za-z\d_#@$%^&*]{8,15}$", ErrorMessage = "\"Password must be 8-15 characters long and contain at least one lowercase, one uppercase, one digit, and one special character (_ # @ $ % ^ & *).\"")]
        public string Password { get; set; }
        [Remote(action: "CheckConfirmPassword", controller: "Account",
         AdditionalFields = "Password", ErrorMessage = "Please Confirm Password")]
        public string ConfirmPassword { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }

    }
}
