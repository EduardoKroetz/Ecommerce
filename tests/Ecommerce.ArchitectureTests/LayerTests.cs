using System.Reflection;
using System.Runtime.CompilerServices;
using NetArchTest.Rules;

namespace Ecommerce.ArchitectureTests;

// Dependencies between the layers (CLAUDE.md, ADR 0010, ADR 0019, ADR 0026)
public class LayerTests
{
    [Fact]
    public void Domain_DoesNotDependOnOtherLayersOrFrameworks()
    {
        var result = Types.InAssembly(Assemblies.Domain)
            .ShouldNot()
            .HaveDependencyOnAny("Ecommerce.Application", "Ecommerce.Infra", "Ecommerce.Api", "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore")
            .GetResult();

        ArchitectureAssert.NoViolations(
            FailingTypes(result),
            rule: "The Domain depends on nothing: no other layer, EF Core or ASP.NET Core (CLAUDE.md, \"Mapa\").",
            fix: "Move the dependency out of the Domain: persistence and mapping go to the Infra (AppDbContext), use cases to the Application. Entities use only domain types.");
    }

    [Fact]
    public void Application_DoesNotDependOnInfraApiOrFrameworks()
    {
        var result = Types.InAssembly(Assemblies.Application)
            .ShouldNot()
            .HaveDependencyOnAny("Ecommerce.Infra", "Ecommerce.Api", "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore")
            .GetResult();

        ArchitectureAssert.NoViolations(
            FailingTypes(result),
            rule: "The Application does not depend on the Infra, the Api, EF Core or ASP.NET Core (ADR 0010).",
            fix: "Declare an interface in Application/Interfaces (repository, IUnitOfWork, provider) and implement it in the Infra. HTTP concerns stay in the Api.");
    }

    [Fact]
    public void Controllers_DependOnlyOnServicesAndDtos()
    {
        var result = Types.InAssembly(Assemblies.Api)
            .That().ResideInNamespace("Ecommerce.Api.Controllers")
            .ShouldNot()
            .HaveDependencyOnAny(
                "Ecommerce.Infra",
                "Ecommerce.Application.Interfaces",
                "Ecommerce.Domain.Entities",
                "Microsoft.EntityFrameworkCore")
            .GetResult();

        ArchitectureAssert.NoViolations(
            FailingTypes(result),
            rule: "Controllers depend only on the Application services and DTOs (CLAUDE.md, \"Mapa\").",
            fix: "Call an Application service, which uses the repositories and the unit of work. Receive and return DTOs, never entities.");
    }

    [Fact]
    public void DomainInternals_AreVisibleOnlyToInfra()
    {
        var violations = Assemblies.Domain.GetCustomAttributes<InternalsVisibleToAttribute>()
            .Select(a => a.AssemblyName)
            .Where(name => name != "Ecommerce.Infra");

        ArchitectureAssert.NoViolations(
            violations,
            rule: "Only the Infra sees the Domain internals (ADR 0019).",
            fix: "Remove the InternalsVisibleTo from Ecommerce.Domain.csproj. Cross-aggregate navigations are used only by the Infra queries, and tests use the public API (ADR 0025).");
    }

    [Fact]
    public void Repositories_ImplementTheirInterfaceInInfra()
    {
        var violations = new List<string>();
        foreach (var contract in Assemblies.RepositoryInterfaces)
        {
            var implementations = Assemblies.Infra.GetTypes().Where(t => t.IsClass && contract.IsAssignableFrom(t)).ToList();
            var expectedName = contract.Name[1..];

            if (!contract.Name.StartsWith('I') || !contract.Name.EndsWith("Repository", StringComparison.Ordinal))
                violations.Add($"{contract.Name}: not named I{{X}}Repository");
            if (implementations is not [var implementation])
                violations.Add($"{contract.Name}: {implementations.Count} implementations in Infra");
            else if (implementation.Name != expectedName || implementation.Namespace != "Ecommerce.Infra.Repositories")
                violations.Add($"{contract.Name}: implemented by {implementation.FullName}, expected Ecommerce.Infra.Repositories.{expectedName}");
        }

        ArchitectureAssert.NoViolations(
            violations,
            rule: "Each IXRepository has one implementation, XRepository in Infra/Repositories (ADR 0010).",
            fix: "Name the interface I{Root}Repository, in Application/Interfaces/Repositories, and implement it once in Ecommerce.Infra.Repositories.{Root}Repository.");
    }

    [Fact]
    public void Projections_AreStaticClassesNamedAfterAnAggregate()
    {
        var roots = Assemblies.AggregateRoots.Select(t => t.Name).ToHashSet();

        var violations = Assemblies.Infra.GetTypes()
            .Where(t => t.Namespace == "Ecommerce.Infra.Projections" && !t.IsDefined(typeof(CompilerGeneratedAttribute)) && !t.IsNested)
            .Where(t => !(t.IsAbstract && t.IsSealed)
                || !t.Name.EndsWith("Projections", StringComparison.Ordinal)
                || !roots.Contains(t.Name[..^"Projections".Length]))
            .Select(t => t.Name);

        ArchitectureAssert.NoViolations(
            violations,
            rule: "Projections are static classes named {Root}Projections, one per aggregate (ADR 0026).",
            fix: "Make the class static, with static members, named after the aggregate root (OrderProjections), and reference it directly, without DI.");
    }

    private static IEnumerable<string> FailingTypes(TestResult result) =>
        result.FailingTypes?.Select(t => t.FullName) ?? [];
}
