namespace Ecommerce.Application.Interfaces.Infra;

public interface IUser
{
    string Id { get; set; }
    string Email { get; set; }
    string Name { get; set; }
}
