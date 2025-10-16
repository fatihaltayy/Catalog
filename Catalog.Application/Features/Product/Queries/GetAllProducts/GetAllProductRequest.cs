using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Application.Features.Product.Queries.GetAllProducts
{
    public record GetAllProductsRequest() : IRequest<GetAllProductResponse>;

    // Not :  Aslında aşağıdaki DTO nesnesini yazmamıza gerek yoktu.Fakat Klasör yapısına uygun olması icin DataTransferObject altındaki
    //          ProductDisplayResponse record'unu aynan buraya alıyoruz 
    //          Sonuna "alternate" dememizin sebebi de : iki nesneyi karıstırmamak.

    public record ProductDisplayResponseAlternate(
        int Id,
        string name,
        string? Description,
        decimal Price,
        double? Raiting);

    public record GetAllProductResponse(
        bool IsSuccess,
        int TotalCount,
        IEnumerable<ProductDisplayResponseAlternate> ProductDisplays,        
        List<string>? Errors
        );

}
