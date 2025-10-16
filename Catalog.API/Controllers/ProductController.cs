using Catalog.Application.Features.Product.Comment.CreateNewProduct;
using Catalog.Application.Features.Product.Queries.GetAllProducts;
using Catalog.Application.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMediator _mediator;
        //private readonly GetAllProductsRequestHandler _getallProductsRequestHandler;

        public ProductController(IProductService productService,IMediator mediator)
        {
            _productService = productService;
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            //1.istegi olustur:
            var request = new GetAllProductsRequest();
            //2.Bu istegi alacak olan handler ile calis (enjecte et)

            var response = await _mediator.Send(request);
            
            //var response = await _getallProductsRequestHandler.Handle(request);
            // kod service patterni
            return Ok(response);

            //var products = await _productService.GetProducts();
            //return Ok(products);
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateNewProductRequest request)
        {
            if (ModelState.IsValid)
            {
                var response = await _mediator.Send(request);
                return Created($"Https://mydomain.com/products/{response.CreatedProductId}",request);
            }

            return BadRequest(ModelState);

        }

    }
}
