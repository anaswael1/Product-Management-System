using System.ComponentModel.DataAnnotations;

namespace ProductManagmentSystem.Models.CustomAttributes
{
    public class UniqueUserNameAttribute : ValidationAttribute
    {
        private AppDbContext _context = new AppDbContext();

        public override bool IsValid(object? value)
        {
            if (value == null)
                return false;

            string userName = value.ToString()!;
            if (_context.Accounts.Any(x => x.UserName == userName))
                return false;

            return true;
        }
    }
}
