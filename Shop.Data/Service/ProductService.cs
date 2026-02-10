using Microsoft.EntityFrameworkCore;
using Shop.Data.Entities;
using System.Diagnostics;

namespace Shop.Data.Service
{
    public class ProductService
    {
        private readonly ShopDbContext _context;

        public ProductService(ShopDbContext context)
        {
            _context = context;
        }
        
        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Products.Include(p => p.Category).ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddProductAsync(Product product, string userRole)
        {
            if (product.Name == null || product.Price < 0)
                throw new ArgumentException("Invalid product details");

            if (product.CategoryId.HasValue)
            {
                var categoryExists = await _context.Categories.AnyAsync(c => c.Id == product.CategoryId.Value);
                if (!categoryExists)
                    throw new ArgumentException("Category does not exist");
            }

            if (userRole != "Admin")
                throw new UnauthorizedAccessException("Only admin users can add products");

            product.Category = null;
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }


        public async Task DeleteProductAsync(int productId, string userRole)
        {
            if (userRole != "Admin")
                throw new UnauthorizedAccessException("Only admin users can delete products");

            var product = await GetProductByIdAsync(productId);
            if (product == null) return;
            
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateProductAsync(Product product, string userRole)
        {
            if (product.Name == null || product.Price < 0)
                throw new ArgumentException("Invalid product details");

            if (product.CategoryId.HasValue)
            {
                var categoryExists = await _context.Categories.AnyAsync(c => c.Id == product.CategoryId.Value);
                if (!categoryExists)
                    throw new ArgumentException("Category does not exist");
            }
             
            if (userRole != "Admin")
                throw new UnauthorizedAccessException("Only admin users can update products");

            var existingProduct = await GetProductByIdAsync(product.Id);
            if (existingProduct == null) return;
            
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;
            existingProduct.CategoryId = product.CategoryId;

            await _context.SaveChangesAsync();
        }
    }
}