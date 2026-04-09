namespace ProductManagmentSystem.Models.Repositories
{
    public interface IProductRepository
    {
        public List<Product> GetAllProducts();
        public Product GetProductById(int id);
        public void AddProduct(Product product);
        public void DeleteProduct(Product product);
        public void DeleteProductById(int id);
        public void UpdateProduct(Product product);
        public bool BuyProduct(int productId, int quantity, int userId);

    }
}
