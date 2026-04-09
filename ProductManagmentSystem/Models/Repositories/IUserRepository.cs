namespace ProductManagmentSystem.Models.Repositories
{
    public interface IUserRepository
    {
        public List<User> GetUsers();
        public User GetUserById(int id);
        public void AddUser(User user, string UserName, string Password);
        public void UpdateUser(User updatedUser);
        public void UpdateCustomerBalance(int id, decimal totalPrice);
        public void DeleteUser(User user);
    }
}
