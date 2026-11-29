using Ecommerce.Api.Authorization;
using Ecommerce.Application.DTOs;
using Ecommerce.Application.DTOs.ProductCategories;
using Ecommerce.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class ProductCategoriesController(ProductCategoryService productCategoryService) : ControllerBase
{
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductCategoryByIdAsync(int id)
    {
        var productCategory = await productCategoryService.GetByIdAsync(id);

        return Ok(productCategory);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductCategoriesAsync([FromQuery] PaginationQuery query)
    {
        var productCategories = await productCategoryService.SearchAsync(query);

        return Ok(productCategories);
    }

    [HttpPost]
    [Authorize(Policy = Policies.RequireSeller)]
    public async Task<IActionResult> CreateProductCategoryAsync([FromBody] CreateProductCategoryRequest request)
    {
        var productCategory = await productCategoryService.CreateAsync(request);

        return CreatedAtAction(
            actionName: nameof(GetProductCategoryByIdAsync),
            routeValues: new { id = productCategory.Id },
            value: productCategory);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.RequireSeller)]
    public async Task<IActionResult> UpdateProductCategoryAsync(int id, [FromBody] UpdateProductCategoryRequest request)
    {
        var productCategory = await productCategoryService.UpdateAsync(id, request);

        return Ok(productCategory);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.RequireSeller)]
    public async Task<IActionResult> DeleteProductCategoryAsync(int id)
    {
        await productCategoryService.DeleteAsync(id);

        return NoContent();
    }
}
