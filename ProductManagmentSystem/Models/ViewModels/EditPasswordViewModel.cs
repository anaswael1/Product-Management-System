using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ProductManagmentSystem.Models.ViewModels
{
    public class EditPasswordViewModel
    {
        public int Id { get; set; }
        public string OldPassword { get; set; }
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[_#@$%^&*])[A-Za-z\d_#@$%^&*]{8,15}$",
            ErrorMessage = "\"Password must be 8-15 characters long and contain at least one lowercase, one uppercase, one digit, and one special character (_ # @ $ % ^ & *).\"")]
        [Required]
        public string NewPassword { get; set; }
        [Remote(action: "CheckConfirmPassword", controller: "Account",
         AdditionalFields = "NewPassword", ErrorMessage = "Please Confirm Password")]
        [Required]
        public string ConfirmPassword { get; set; }
    }
}
