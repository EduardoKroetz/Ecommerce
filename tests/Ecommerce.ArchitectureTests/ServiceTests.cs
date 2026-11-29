namespace Ecommerce.ArchitectureTests;

// Service and entry point signatures (Conventions, "Services"; ADR 0013)
public class ServiceTests
{
    private const int MaxParameters = 3;

    [Fact]
    public void PublicServiceMethods_HaveAtMostThreeParameters()
    {
        var violations = Assemblies.Services
            .SelectMany(t => Assemblies.DeclaredMethods(t).Select(m => (Type: t, Method: m)))
            .Where(x => x.Method.GetParameters().Length > MaxParameters)
            .Select(x => Assemblies.Describe(x.Type, x.Method));

        Assert.Empty(violations);
    }

    [Fact]
    public void RepositoriesServicesAndControllers_DoNotTakeCancellationToken()
    {
        var violations = Assemblies.RepositoryInterfaces.Concat(Assemblies.Services).Concat(Assemblies.Controllers)
            .SelectMany(t => Assemblies.DeclaredMethods(t).Concat(t.IsInterface ? t.GetMethods() : []).Select(m => (Type: t, Method: m)))
            .Where(x => x.Method.GetParameters().Any(p => p.ParameterType == typeof(CancellationToken)))
            .Select(x => Assemblies.Describe(x.Type, x.Method))
            .Distinct();

        Assert.Empty(violations);
    }
}
