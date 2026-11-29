using System.Reflection;
using Ecommerce.Domain.Entities;

namespace Ecommerce.ArchitectureTests;

// Aggregate boundaries (domain-model.md, ADR 0015, ADR 0016)
public class AggregateTests
{
    // Public navigations between aggregates accepted in domain-model.md ("Referências por navegação")
    private static readonly HashSet<string> _publicNavigationExceptions = [$"{nameof(Product)}.{nameof(Product.Categories)}"];

    [Fact]
    public void Repositories_ExistOnlyForAggregateRoots()
    {
        var roots = Assemblies.AggregateRoots.Select(t => t.Name).ToHashSet();

        var violations = Assemblies.RepositoryInterfaces
            .Where(t => !roots.Contains(t.Name[1..^"Repository".Length]))
            .Select(t => t.Name);

        ArchitectureAssert.NoViolations(
            violations,
            rule: "Only aggregate roots have a repository (domain-model.md).",
            fix: "Load and change the entity through the repository and the methods of its root. If the entity is really a root, implement IAggregateRoot and add it to the aggregate map in domain-model.md.");
    }

    [Fact]
    public void NavigationsToOtherAggregates_AreNotPublic()
    {
        var violations = new List<string>();
        foreach (var entity in Assemblies.Entities)
        {
            foreach (var property in Assemblies.DeclaredProperties(entity).Where(p => p.GetMethod?.IsPublic == true))
            {
                var target = Assemblies.ElementType(property.PropertyType) ?? property.PropertyType;
                var name = Assemblies.Describe(entity, property);

                if (Assemblies.IsAggregateRoot(target) && target != entity && !IsOwnRoot(entity, target)
                    && !_publicNavigationExceptions.Contains(name))
                {
                    violations.Add(name);
                }
            }
        }

        ArchitectureAssert.NoViolations(
            violations,
            rule: "Navigations to another aggregate are internal (ADR 0016).",
            fix: "Make the navigation internal and reference the other aggregate by its id: commands load it through its repository, and only the Infra queries navigate. A public exception is listed in domain-model.md and in this test.");
    }

    [Fact]
    public void EntitiesInsideAnAggregate_HaveNoPublicConstructor()
    {
        var violations = Assemblies.Entities
            .Where(t => !Assemblies.IsAggregateRoot(t))
            .Where(t => t.GetConstructors(BindingFlags.Public | BindingFlags.Instance).Length > 0)
            .Select(t => t.Name);

        ArchitectureAssert.NoViolations(
            violations,
            rule: "Entities inside an aggregate are created by their root (domain-model.md).",
            fix: "Make the constructor internal and create the entity in a root method (Cart.AddItem) or in the root constructor, from the data it receives (Order from OrderItemData).");
    }

    // An entity that is not a root belongs to the root that holds a collection of it (CartItem in Cart.Items)
    private static bool IsOwnRoot(Type entity, Type root) =>
        !Assemblies.IsAggregateRoot(entity)
        && Assemblies.DeclaredProperties(root).Any(p => Assemblies.ElementType(p.PropertyType) == entity);
}
