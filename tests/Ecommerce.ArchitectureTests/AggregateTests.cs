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

        Assert.Empty(violations);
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

        Assert.Empty(violations);
    }

    [Fact]
    public void EntitiesInsideAnAggregate_HaveNoPublicConstructor()
    {
        var violations = Assemblies.Entities
            .Where(t => !Assemblies.IsAggregateRoot(t))
            .Where(t => t.GetConstructors(BindingFlags.Public | BindingFlags.Instance).Length > 0)
            .Select(t => t.Name);

        Assert.Empty(violations);
    }

    // An entity that is not a root belongs to the root that holds a collection of it (CartItem in Cart.Items)
    private static bool IsOwnRoot(Type entity, Type root) =>
        !Assemblies.IsAggregateRoot(entity)
        && Assemblies.DeclaredProperties(root).Any(p => Assemblies.ElementType(p.PropertyType) == entity);
}
