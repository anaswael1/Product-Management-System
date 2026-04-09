using ProductManagmentSystem.Models.Repositories;

namespace ProductManagmentSystem.Models.BusinessLogic
{
    public class CategoryRepository : ICategoryRepository
    {
        AppDbContext _context;
        public CategoryRepository(AppDbContext context)
        {
            this._context = context;
        }

        public List<Category> GetCategories()
            => _context.Categories.ToList();

        public Category GetCategoryById(int id)
            => _context.Categories.FirstOrDefault(x => x.Id == id)!;

        public void AddCategory(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
        }

        public void DeleteCategory(Category category)
        {
            _context.Categories.Remove(category);
            _context.SaveChanges();
        }
        public void UpdateCategory(Category category)
        {
            Category categoryToUpdate = GetCategoryById(category.Id);
            categoryToUpdate.Name = category.Name;
            _context.SaveChanges();
        }
    }
}
