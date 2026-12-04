namespace Ecommerce.ArchitectureTests;

// Service and entry point signatures (Conventions, "Services"; ADR 0016)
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

        ArchitectureAssert.NoViolations(
            violations,
            rule: "Public service methods take at most 3 parameters (Conventions, \"Services\").",
            fix: "Group the parameters in an input object: a {Action}{Resource}Request in Application/DTOs.");
    }

    [Fact]
    public void RepositoriesServicesAndControllers_DoNotTakeCancellationToken()
    {
        var violations = Assemblies.RepositoryInterfaces.Concat(Assemblies.Services).Concat(Assemblies.Controllers)
            .SelectMany(t => Assemblies.DeclaredMethods(t).Concat(t.IsInterface ? t.GetMethods() : []).Select(m => (Type: t, Method: m)))
            .Where(x => x.Method.GetParameters().Any(p => p.ParameterType == typeof(CancellationToken)))
            .Select(x => Assemblies.Describe(x.Type, x.Method))
            .Distinct();

        ArchitectureAssert.NoViolations(
            violations,
            rule: "Repositories, services and controllers do not take a CancellationToken (ADR 0016).",
            fix: "Remove the parameter. Reads get the request token from ICancellationTokenProvider, inside the repository; writes are never cancelled.");
    }
}
