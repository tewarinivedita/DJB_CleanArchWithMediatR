using DJB_Core.Entities;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using DJB_Application.Commands;
using DJB_Application.Queries;

namespace DJB_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IMediator mediator) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> AddProductAsync([FromBody] ProductEntity product)
        {
            var result = await mediator.Send(new AddProductCommand(product));
            return Ok(result);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAllProductsAsync()
        {
            var result = await mediator.Send(new GetAllProductsQuery());
            return Ok(result);
        }
        
        [HttpGet("{productId}")]
        public async Task<IActionResult> GetProductAsync([FromRoute] Guid productId)
        {
            var result = await mediator.Send(new GetProductByIdQuery(productId));
            return Ok(result);
        }

        [HttpPut("{productId}")]
        public async Task<IActionResult> GetProductAsync([FromRoute] Guid productId,[FromBody] ProductEntity product)
        {
            var result = await mediator.Send(new UpdateProductCommand(productId, product));
            return Ok(result);
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> DeleteProductAsync([FromRoute] Guid productId)
        {
            var result = await mediator.Send(new DeleteProductCommand(productId));
            return Ok(result);
        }
    }
}
