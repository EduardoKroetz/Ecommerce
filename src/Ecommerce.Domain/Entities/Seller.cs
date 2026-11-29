namespace Ecommerce.Domain.Entities;

public class Seller : BaseEntity, IAggregateRoot
{
    public required string UserId { get; set; }
}
