using System.Linq.Expressions;
using Ecommerce.Application.DTOs.ProductCategories;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Infra.Projections;

internal static class ProductCategoryProjections
{
    public static Expression<Func<ProductCategory, ProductCategoryResponse>> ToResponse => productCategory => new ProductCategoryResponse
    {
        Id = productCategory.Id,
        Name = productCategory.Name
    };
}
