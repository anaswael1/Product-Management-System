using ProductManagmentSystem.Models.Repositories;

namespace ProductManagmentSystem.Models.BusinessLogic
{
    public class OrderRepository : IOrderRepository
    {
        AppDbContext _context;
        public OrderRepository(AppDbContext context)
        {
            this._context = context;
        }

        public List<Order> GetOrders()
            => _context.Orders.ToList();
    }
}
