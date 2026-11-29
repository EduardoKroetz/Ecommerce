using System.Reflection;
using Ecommerce.Domain.Entities;

namespace Ecommerce.ArchitectureTests;

// Rich and anemic entities (Conventions, "Entidades"; ADR 0014). The style is derived from the setters: all private
// is rich, all public is anemic, and a mix of both is rejected
public class EntityTests
{
    [Fact]
    public void Entities_InheritBaseEntity()
    {
        var violations = Assemblies.Domain.GetTypes()
            .Where(t => t.Namespace == "Ecommerce.Domain.Entities" && t.IsClass && !t.IsNested && t != typeof(BaseEntity))
            .Where(t => !t.IsDefined(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute)))
            .Where(t => !t.IsSubclassOf(typeof(BaseEntity)))
            .Select(t => t.Name);

        ArchitectureAssert.NoViolations(
            violations,
            rule: "Every entity inherits BaseEntity (Conventions, \"Entidades\").",
            fix: "Inherit BaseEntity, which provides the Id. A data type that is not an entity is a struct (OrderItemData).");
    }

    [Fact]
    public void Entities_AreEitherFullyRichOrFullyAnemic()
    {
        var violations = Assemblies.Entities
            .Where(t => Setters(t).Any(s => s.IsPublic) && Setters(t).Any(s => !s.IsPublic))
            .Select(t => $"{t.Name}: public setters on {string.Join(", ", Setters(t).Where(s => s.IsPublic).Select(s => s.Name[4..]))}");

        ArchitectureAssert.NoViolations(
            violations,
            rule: "An entity is fully rich or fully anemic: all setters private, or all public (ADR 0014).",
            fix: "In a rich entity, make the setter private and change the value in the constructor or in an entity method: Update(...) for properties without a rule of their own, a dedicated method when the change has one (Cancel). An anemic entity (pure CRUD) keeps every setter public.");
    }

    [Fact]
    public void RichEntities_HavePrivateParameterlessConstructorForEf()
    {
        var violations = RichEntities()
            .Where(t => t.GetConstructor(BindingFlags.NonPublic | BindingFlags.Instance, Type.EmptyTypes) is not { IsPrivate: true })
            .Select(t => t.Name);

        ArchitectureAssert.NoViolations(
            violations,
            rule: "Rich entities have a private parameterless constructor, used only by EF (Conventions, \"Entidades\").",
            fix: "Add private {Entity}() { } // EF, initializing the non-nullable references with null! when needed.");
    }

    [Fact]
    public void RichEntities_ExposeCollectionsAsReadOnlyOverPrivateList()
    {
        var violations = new List<string>();
        foreach (var entity in RichEntities())
        {
            foreach (var property in Assemblies.DeclaredProperties(entity))
            {
                var element = Assemblies.ElementType(property.PropertyType);
                if (element is null)
                    continue;

                var field = entity.GetField($"_{char.ToLowerInvariant(property.Name[0])}{property.Name[1..]}", BindingFlags.NonPublic | BindingFlags.Instance);
                if (property.PropertyType != typeof(IReadOnlyCollection<>).MakeGenericType(element))
                    violations.Add($"{Assemblies.Describe(entity, property)}: {property.PropertyType.Name} instead of IReadOnlyCollection");
                if (field is not { IsPrivate: true, IsInitOnly: true } || field.FieldType != typeof(List<>).MakeGenericType(element))
                    violations.Add($"{Assemblies.Describe(entity, property)}: no private readonly List<{element.Name}> field named after it");
            }
        }

        ArchitectureAssert.NoViolations(
            violations,
            rule: "Rich entities expose collections as IReadOnlyCollection<T> over a private readonly List<T> field (Conventions, \"Entidades\").",
            fix: "Declare private readonly List<T> _items = []; and expose public IReadOnlyCollection<T> Items => _items.AsReadOnly();. The collection changes only through entity methods.");
    }

    // The setters written in the entity itself (BaseEntity.Id is not one)
    private static IEnumerable<MethodInfo> Setters(Type entity) =>
        Assemblies.DeclaredProperties(entity).Select(p => p.SetMethod).OfType<MethodInfo>();

    private static IEnumerable<Type> RichEntities() =>
        Assemblies.Entities.Where(t => Setters(t).Any() && Setters(t).All(s => !s.IsPublic));
}
