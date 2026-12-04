using System.Reflection;
using Ecommerce.Domain.Entities;

namespace Ecommerce.ArchitectureTests;

// Ubiquitous language (domain-model.md, "Glossário"; ADR 0015)
public class LanguageTests
{
    private const BindingFlags AllMembers =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    // The roles keep the link to the identity; every other entity refers to a role
    private static readonly HashSet<Type> _entitiesWithUserId = [typeof(Customer), typeof(Seller)];

    [Fact]
    public void Code_NeverUsesTheTermBuyer()
    {
        var violations = Assemblies.Source
            .SelectMany(a => a.GetTypes())
            .SelectMany(t => Names(t).Select(n => (Type: t, Name: n)))
            .Where(x => x.Name.Contains("Buyer", StringComparison.OrdinalIgnoreCase))
            .Select(x => $"{x.Type.FullName}: {x.Name}")
            .Distinct();

        ArchitectureAssert.NoViolations(
            violations,
            rule: "The buyer role is Customer, never Buyer (domain-model.md, \"Glossário\").",
            fix: "Rename to Customer (CustomerId, customerId).");
    }

    [Fact]
    public void UserId_AppearsOnlyInTheRoleEntities()
    {
        var violations = Assemblies.Entities
            .Where(t => !_entitiesWithUserId.Contains(t))
            .Where(t => Names(t).Any(n => n.Contains("UserId", StringComparison.OrdinalIgnoreCase)))
            .Select(t => t.Name);

        ArchitectureAssert.NoViolations(
            violations,
            rule: "UserId belongs to the identity: among the entities, only Customer and Seller keep it (ADR 0015).",
            fix: "Reference the role instead: CustomerId or SellerId, read from ICurrentUserProvider.");
    }

    // The type name, its members and the parameters of its methods
    private static IEnumerable<string> Names(Type type) =>
        new[] { type.Name }
            .Concat(type.GetMembers(AllMembers).Select(m => m.Name))
            .Concat(type.GetMethods(AllMembers).SelectMany(m => m.GetParameters()).Select(p => p.Name ?? ""))
            .Concat(type.GetConstructors(AllMembers).SelectMany(c => c.GetParameters()).Select(p => p.Name ?? ""));
}
