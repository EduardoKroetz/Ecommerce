using Ecommerce.Application.Interfaces.Infra;
using Microsoft.AspNetCore.Identity;

namespace Ecommerce.Infra.Identity;

public class ApplicationUser : IdentityUser, IUser
{
    public required string Name { get; set; }

    // Identity allows a null email, but this app never creates a user without one (RequireUniqueEmail and the
    // registration DTOs). The database column is still nullable: the invariant is kept by the application
    string IUser.Email
    {
        get => Email!;
        set => Email = value;
    }
}
