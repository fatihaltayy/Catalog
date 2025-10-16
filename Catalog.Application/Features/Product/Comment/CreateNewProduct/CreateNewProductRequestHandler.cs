using Catalog.Application.Contracts;
using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Application.Features.Product.Comment.CreateNewProduct
{
    public class CreateNewProductRequestHandler : IRequestHandler<CreateNewProductRequest, CreateNewProductResponse>
    {
        private readonly IProductRepository productRepository;

        public CreateNewProductRequestHandler(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        public async Task<CreateNewProductResponse> Handle(CreateNewProductRequest request, CancellationToken cancellationToken)
        {
            var product = request.Adapt<Entities.Product>();
            await productRepository.Create(product);

            return new CreateNewProductResponse(CreatedProductId: product.Id);

        }
    }
}
