using Microsoft.EntityFrameworkCore;
using Shop.Data.Entities;

namespace Shop.Data.Service
{
    public class CategoryService
    {
        private readonly ShopDbContext _context;
        public CategoryService(ShopDbContext context)
        {
            _context = context; 
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task AddCategoryAsync(Category category, string userRole)
        {
            if (userRole != "Admin")
                throw new UnauthorizedAccessException("Only admin users can add categories");

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(int categoryId, string userRole)
        {
            if (userRole != "Admin")
                throw new UnauthorizedAccessException("Only admin users can delete categories");
        
            var category = await _context.Categories.FindAsync(categoryId);
            if (category == null) return;

            var hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == categoryId);
            if (hasProducts)
                throw new InvalidOperationException("Cannot delete category because it contains products");

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCategoryAsync(int categoryId, string newName, string userRole)
        {
            if (userRole != "Admin")
                throw new UnauthorizedAccessException("Only admin users can update categories");
        
            var category = await _context.Categories.FindAsync(categoryId);
            if (category == null) return;

            if (string.IsNullOrWhiteSpace(newName)) 
                throw new ArgumentException("Name cannot be empty");
            
            category.Name = newName;
            await _context.SaveChangesAsync();     
        }
    }
}