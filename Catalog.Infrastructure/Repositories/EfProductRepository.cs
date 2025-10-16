using Catalog.Application.Contracts;
using Catalog.Entities;
using Catalog.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace Catalog.Infrastructure.Repositories
{
    public class EfProductRepository : IProductRepository
    {

        private readonly EGMCatalogContext _dbContext;

        public EfProductRepository(EGMCatalogContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Create(Product entity)
        {
            await _dbContext.Products.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var product = await _dbContext.Products.AsNoTracking().FirstOrDefaultAsync(x=>x.Id == id);
            _dbContext.Products.Remove(product);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Product>> GetAll()
        {
            return await _dbContext.Products.ToListAsync();
        }

        public async Task<Product> GetById(int id)
        {
            return await _dbContext.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Product>> GetProductsCategoryId(int id)
        {
            return await _dbContext.Products.Where(p => p.CategoryId == id).ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsWithCategory()
        {
            return await _dbContext.Products.Include(p => p.Category).ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchByName(string name)
        {
            return await _dbContext.Products.Where(p => p.Name.Contains(name,StringComparison.OrdinalIgnoreCase)).ToListAsync(); 
        }

        public async Task Update(Product entity)
        {
            _dbContext.Products.Update(entity);
            await _dbContext.SaveChangesAsync();
        }
    }
}
