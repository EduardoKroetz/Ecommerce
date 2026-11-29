using Ecommerce.Api.Authorization;
using Ecommerce.Application.DTOs.Products;
using Ecommerce.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class ProductsController(ProductService productService) : ControllerBase
{
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductByIdAsync(int id)
    {
        var product = await productService.GetByIdAsync(id);

        return Ok(product);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductsAsync([FromQuery] SearchProductsQuery query)
    {
        var products = await productService.SearchAsync(query);

        return Ok(products);
    }

    [HttpPost]
    [Authorize(Policy = Policies.RequireSeller)]
    public async Task<IActionResult> CreateProductAsync([FromBody] CreateProductRequest request)
    {
        var product = await productService.CreateAsync(request);

        return CreatedAtAction(
            actionName: nameof(GetProductByIdAsync),
            routeValues: new { id = product.Id },
            value: product);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.RequireSeller)]
    public async Task<IActionResult> UpdateProductAsync(int id, [FromBody] UpdateProductRequest request)
    {
        var product = await productService.UpdateAsync(id, request);

        return Ok(product);
    }

    [HttpPatch("{id:int}/stock")]
    [Authorize(Policy = Policies.RequireSeller)]
    public async Task<IActionResult> AdjustProductStockAsync(int id, [FromBody] AdjustProductStockRequest request)
    {
        var product = await productService.AdjustStockAsync(id, request);

        return Ok(product);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.RequireSeller)]
    public async Task<IActionResult> DeleteProductAsync(int id)
    {
        await productService.DeleteAsync(id);

        return NoContent();
    }

    [HttpPost("{productId:int}/categories/{productCategoryId:int}")]
    [Authorize(Policy = Policies.RequireSeller)]
    public async Task<IActionResult> AddProductCategoryAsync([FromRoute] int productId, [FromRoute] int productCategoryId)
    {
        await productService.AddCategoryAsync(productId, productCategoryId);

        return NoContent();
    }

    [HttpDelete("{productId:int}/categories/{productCategoryId:int}")]
    [Authorize(Policy = Policies.RequireSeller)]
    public async Task<IActionResult> RemoveProductCategoryAsync([FromRoute] int productId, [FromRoute] int productCategoryId)
    {
        await productService.RemoveCategoryAsync(productId, productCategoryId);

        return NoContent();
    }
}
