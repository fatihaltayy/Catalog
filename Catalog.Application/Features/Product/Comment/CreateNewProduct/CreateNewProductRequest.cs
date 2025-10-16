using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Application.Features.Product.Comment.CreateNewProduct
{
    public record CreateNewProductRequest(
        [Required(ErrorMessage ="Ürün Adı Bos olmamalı")]string name,
        string? Description,
        [Required] decimal Price, 
        int? StockCount, 
        int CategoryId) : IRequest<CreateNewProductResponse>;
    
    public record CreateNewProductResponse(int CreatedProductId);
        
    
}
