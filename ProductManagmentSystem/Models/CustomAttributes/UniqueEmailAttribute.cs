using System.ComponentModel.DataAnnotations;

namespace ProductManagmentSystem.Models.CustomAttributes
{
    public class UniqueEmailAttribute : ValidationAttribute
    {
        private readonly AppDbContext _context = new AppDbContext();
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
                return null;

           
            string email = value.ToString()!;
            if (_context.Users.Any(x => x.Email == email))
                return new ValidationResult("E-mail Must Be Unique");

            return ValidationResult.Success;
        }

    }
}
