using Microsoft.AspNetCore.Mvc;
using ProductManagmentSystem.Models.CustomFilters;
using ProductManagmentSystem.Models.Repositories;

namespace ProductManagmentSystem.Controllers
{
    public class ProductController : Controller
    {
        private IProductRepository _productRepository;
        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public IActionResult Index(int id)
        {
            List<Product> products = _productRepository.GetAllProducts();
            TempData["userId"] = id;
            return View("ProductsView", products);
        }

        public IActionResult ProductDetails(int id, bool buyNow = false)
        {
            Product product = _productRepository.GetProductById(id);
            if (product is null)
                return NotFound();
            ViewBag.BuyNow = buyNow;
            return View(product);
        }

        public IActionResult LoadBuySection(int id)
        {
            var product = _productRepository.GetProductById(id);
            if (product is null)
                return NotFound();

            return PartialView("_BuySection", product);
        }

        [EnsureUserIdFilter]
        public IActionResult Buy(int productId, int quantity = 1)
        {

            int userId = int.Parse(TempData.Peek("userId")?.ToString()!);

            bool transactionSuccess = _productRepository.BuyProduct(productId, quantity, userId);

            if (transactionSuccess)
                TempData["Message"] = "✅ Purchase completed successfully!";
            else
                TempData["Message"] = "❌ Purchase failed. Please try again.";

            TempData.Keep("userId");

            return RedirectToAction("Index", new { id = userId });
        }

        public IActionResult RemoveProduct()
        {
            List<Product> products = _productRepository.GetAllProducts();

            return View("AllProducts", products);
        }

        [HttpPost]
        public IActionResult Remove(int id)
        {
            var product = _productRepository.GetProductById(id);
            if (product == null)
                return NotFound();


            var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", product.Category.Name, product.ImageUrl);

            if (System.IO.File.Exists(imagePath))
            {
                System.IO.File.Delete(imagePath);
            }

            _productRepository.DeleteProduct(product);

            TempData["Message"] = "🗑 Product removed successfully!";
            List<Product> products = _productRepository.GetAllProducts();
            return RedirectToAction("RemoveProduct", products);
        }
    }
}
