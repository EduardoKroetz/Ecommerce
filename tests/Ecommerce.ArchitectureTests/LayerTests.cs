using System.Reflection;
using System.Runtime.CompilerServices;
using NetArchTest.Rules;

namespace Ecommerce.ArchitectureTests;

// Dependencies between the layers (CLAUDE.md, ADR 0008, ADR 0016, ADR 0022)
public class LayerTests
{
    [Fact]
    public void Domain_DoesNotDependOnOtherLayersOrFrameworks()
    {
        var result = Types.InAssembly(Assemblies.Domain)
            .ShouldNot()
            .HaveDependencyOnAny("Ecommerce.Application", "Ecommerce.Infra", "Ecommerce.Api", "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore")
            .GetResult();

        Assert.Empty(FailingTypes(result));
    }

    [Fact]
    public void Application_DoesNotDependOnInfraApiOrFrameworks()
    {
        var result = Types.InAssembly(Assemblies.Application)
            .ShouldNot()
            .HaveDependencyOnAny("Ecommerce.Infra", "Ecommerce.Api", "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore")
            .GetResult();

        Assert.Empty(FailingTypes(result));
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

        Assert.Empty(FailingTypes(result));
    }

    [Fact]
    public void DomainInternals_AreVisibleOnlyToInfra()
    {
        var friends = Assemblies.Domain.GetCustomAttributes<InternalsVisibleToAttribute>().Select(a => a.AssemblyName);

        Assert.Equal(["Ecommerce.Infra"], friends);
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

        Assert.Empty(violations);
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

        Assert.Empty(violations);
    }

    private static IEnumerable<string> FailingTypes(TestResult result) =>
        result.FailingTypes?.Select(t => t.FullName) ?? [];
}
