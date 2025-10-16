using Catalog.Application.Contracts;
using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Application.Features.Product.Queries.GetAllProducts
{
    
    public class GetAllProductsRequestHandler : IRequestHandler<GetAllProductsRequest,GetAllProductResponse>
    {
        private readonly IProductRepository productRepository;  

        public GetAllProductsRequestHandler(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        public async Task<GetAllProductResponse> Handle(GetAllProductsRequest request, CancellationToken cancellationToken)
        {
            var product = await productRepository.GetAll();
            //var responseDto = product.Select
            //    (
            //    p => new ProductDisplayResponseAlternate(
            //        Id: p.Id,
            //        name: p.Name,
            //        Description: p.Description,
            //        Price: p.Price,
            //        Raiting: p.Raiting
            //        )
            //    );

            var responseDto = product.Adapt<IEnumerable<ProductDisplayResponseAlternate>>();

            if (responseDto != null)
            {
                return new GetAllProductResponse(IsSuccess: true, responseDto.Count(), responseDto, null);
            }

            return new GetAllProductResponse(IsSuccess: false, 0, null, new() { "Ürünler çekilemedi." });
        }






        //public async Task<GetAllProductResponse> Handle(GetAllProductsRequest request)
        //{
        //    var product = await productRepository.GetAll();
        //    var responseDto = product.Select
        //        (
        //        p => new ProductDisplayResponseAlternate(
        //            Id: p.Id,
        //            name: p.Name,
        //            Description: p.Description,
        //            Price: p.Price,
        //            Raiting: p.Raiting
        //            )
        //        );

        //    if(responseDto != null)
        //    {
        //        return new GetAllProductResponse(IsSuccess: true, responseDto.Count(), responseDto, null);
        //    }

        //    return new GetAllProductResponse(IsSuccess: false, 0, null, new() { "Ürünler çekilemedi."});

        //}

    }
}
