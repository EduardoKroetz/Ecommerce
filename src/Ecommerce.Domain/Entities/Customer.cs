namespace Ecommerce.Domain.Entities;

public class Customer : BaseEntity, IAggregateRoot
{
    public required string UserId { get; set; }
}
