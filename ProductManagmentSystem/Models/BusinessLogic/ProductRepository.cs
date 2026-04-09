using ProductManagmentSystem.Models.Repositories;

namespace ProductManagmentSystem.Models.BusinessLogic
{
    public class ProductRepository : IProductRepository
    {
        private AppDbContext _context;
        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }
        public List<Product> GetAllProducts()
        => _context.Products.ToList();


        public Product GetProductById(int id)
        => _context.Products.FirstOrDefault(x => x.Id == id)!;

        public void AddProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void DeleteProduct(Product product)
        {
            _context.Products.Remove(product);
            _context.SaveChanges();
        }

        public void DeleteProductById(int id)
        {
            Product product = GetProductById(id);
            DeleteProduct(product);
            _context.SaveChanges();
        }
        public void UpdateProduct(Product product)
        {
            Product productToUpdate = GetProductById(product.Id);
            productToUpdate.Name = product.Name;
            productToUpdate.Description = product.Description;
            productToUpdate.Price = product.Price;
            productToUpdate.AvailableQuantity = product.AvailableQuantity;
            productToUpdate.ImageUrl = product.ImageUrl;
            _context.SaveChanges();
        }
        public bool BuyProduct(int productId, int quantity, int userId)
        {
            Product product = GetProductById(productId);
            UserRepository userService = new UserRepository(_context);
            Customer customer = (Customer)userService.GetUserById(userId);

            decimal totalPrice = product.Price * quantity;
            if (totalPrice <= customer.Balance)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {

                    Order newOrder = new Order
                    {
                        OrderDate = DateTime.Now,
                        CustomerId = customer.Id,
                    };
                    _context.Orders.Add(newOrder);
                    _context.SaveChanges();
                    int orderId = newOrder.Id;
                    OrderProducts newOrderProducts = new()
                    {
                        OrderId = orderId,
                        ProductId = product.Id,
                        Quantity = quantity
                    };
                    _context.OrderProducts.Add(newOrderProducts);

                    product.AvailableQuantity -= quantity;
                    _context.SaveChanges();

                    userService.UpdateCustomerBalance(customer.Id, totalPrice);

                    transaction.Commit();
                    return true;
                }
            }
            return false;
        }
    }
}
