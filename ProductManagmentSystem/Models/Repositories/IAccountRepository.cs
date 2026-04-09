namespace ProductManagmentSystem.Models.Repositories
{
    public interface IAccountRepository
    {
        public List<Account> GetAccounts();
        public Account GetAccountByID(int id);
        public Account GetAccountByUserName(string userName);
        public void ChangePassword(int id, string newPassword);
    }
}
