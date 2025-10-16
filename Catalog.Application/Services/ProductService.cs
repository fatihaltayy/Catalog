using Catalog.Application.Contracts;
using Catalog.Application.DataTransferObject;
using Catalog.Entities;
//using Catalog.Infrastructure.Data;
//using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Services
{
    public class ProductService : IProductService
    {
        // dbcontext nesnesi izole edilmeli Cünkü gelecekte veri deposuyla nasıl calısıcağımız bilgisi degistiginde bu class'a mudehale etmek istemitoeu
        //private readonly EGMCatalogContext _dbContext;

        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public Task<int> CreateNewProduct(Product product)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ProductDisplayResponse>> GetProducts()
        {
            var products = await _productRepository.GetAll();

            return products.Select(p => new ProductDisplayResponse(
                Id: p.Id,
                name: p.Name,
                Description: p.Description,
                Price: p.Price,
                Raiting: p.Raiting
                ));
        }
    }
}
