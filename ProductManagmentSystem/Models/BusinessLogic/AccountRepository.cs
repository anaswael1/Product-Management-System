using Microsoft.EntityFrameworkCore;
using ProductManagmentSystem.Models.Repositories;

namespace ProductManagmentSystem.Models.BusinessLogic
{
    public class AccountRepository : IAccountRepository
    {
        private readonly AppDbContext _context;
        public AccountRepository(AppDbContext context)
        {
            _context = context;
        }


        public List<Account> GetAccounts()
        => _context.Accounts.AsNoTracking().ToList();
        public Account GetAccountByID(int id)
        => _context.Accounts.AsNoTracking().FirstOrDefault(x => x.UserId == id)!;

        public Account GetAccountByUserName(string userName)
        => _context.Accounts.AsNoTracking().FirstOrDefault(x => x.UserName == userName)!;

        public void ChangePassword(int id, string newPassword)
        {
            var account = GetAccountByID(id);
            var userAccount = _context.Accounts.AsNoTracking().FirstOrDefault(x => x.UserId == id);
            if (userAccount is null)
                return;

            userAccount.Password = newPassword;
            _context.SaveChanges();
        }

    }
}
