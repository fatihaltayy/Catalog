using Catalog.Entities;

namespace Catalog.Application.Contracts
{
    public interface IProductRepository : IRepository<Product> // Product a özel
    {
        Task<IEnumerable<Product>> SearchByName(string name);

        Task<IEnumerable<Product>> GetProductsCategoryId(int id);

        Task<IEnumerable<Product>> GetProductsWithCategory();
    }
}
