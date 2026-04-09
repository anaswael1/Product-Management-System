using ProductManagmentSystem.Models.Repositories;

namespace ProductManagmentSystem.Models.BusinessLogic
{
    public class UserRepository : IUserRepository
    {
        //private AppDbContext _context = new AppDbContext();
        private AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            this._context = context;
        }

        public List<User> GetUsers()
        => _context.Users.ToList();
        public User GetUserById(int id)
        => _context.Users.FirstOrDefault(x => x.Id == id)!;

        public void AddUser(User user, string UserName, string Password)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                if (user is Customer newCustomer)
                {
                    _context.Customers.Add(newCustomer);
                }
                else
                {
                    _context.Admins.Add((Admin)user);
                }

                _context.SaveChanges();

                int userId = user.Id;
                _context.Accounts.Add(new Account()
                {
                    UserId = userId,
                    UserName = UserName,
                    Password = Password
                });

                _context.SaveChanges();
                transaction.Commit();
            }
        }

        public void UpdateUser(User updatedUser)
        {
            var user = GetUserById(updatedUser.Id);
            _context.Entry(user).CurrentValues.SetValues(updatedUser);
            _context.SaveChanges();
        }

        public void UpdateCustomerBalance(int id, decimal totalPrice)
        {
            Customer customer = (Customer)_context.Users.FirstOrDefault(x => x.Id == id)!;
            customer.Balance -= totalPrice;
            _context.SaveChanges();
        }

        public void DeleteUser(User user)
        {
            _context.Users.Remove(user);
            _context.SaveChanges();
        }
    }
}
