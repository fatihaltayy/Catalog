using Catalog.Application.DataTransferObject;
using Catalog.Entities;

namespace Catalog.Application.Services
{
    public interface IProductService
    {
        //Uygulama Product nesnesi ile neler yapacak ??
        //Task ürünleri çekebilcek:
        Task<IEnumerable<ProductDisplayResponse>> GetProducts();

        //Yeni ürün eklenebilecek:
        Task<int> CreateNewProduct(Product product);

        //Fiyata göre ürün arayacak:

    }
}
