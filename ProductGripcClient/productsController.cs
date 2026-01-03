using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using ProductGrpcServer;

namespace ProductGripcClient;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(ProductRpc.ProductRpcClient client) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] NewProductRequest request)
    {
        var r = new CreateProductGrpcRequest { Name = request.Name, Price = request.Price };
        var response = await client.CreateProductGrpcAsync(r);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpGet]
    public async Task<IActionResult> ListProducts()
    {
        var r = new ListProductGrpcRequest();
        var response = await client.ListGetProductGrpcAsync(r);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProductById([FromRoute] int id)
    {
        var r = new GetProductByIdGrpcRequest { Id = id };
        var response = await client.GetProductByIdGrpcAsync(r);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProduct(
        [FromRoute] int id,
        [FromBody] UpdateProductRequest request
    )
    {
        var r = new UpdateProductGrpcRequest { Id = id, Price = request.Price };
        var response = await client.UpdateProductGrpcAsync(r);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct([FromRoute] int id)
    {
        var r = new GetProductByIdGrpcRequest { Id = id };
        var response = await client.DeleteProductGrpcAsync(r);
        return response.Success ? Ok(response) : BadRequest(response);
    }
}

public record NewProductRequest(
    [Required, MinLength(3)] string Name,
    [Required, Range(100, int.MaxValue)] double Price
);

public record UpdateProductRequest([Required, Range(100, int.MaxValue)] double Price);
