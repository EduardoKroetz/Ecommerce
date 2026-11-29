using System.Reflection;
using System.Text.RegularExpressions;

namespace Ecommerce.ArchitectureTests;

// Repository naming and signatures (Conventions, "Nomenclatura de repositórios"; ADR 0009, ADR 0020)
public partial class RepositoryTests
{
    private static readonly string[] _roles = ["Customer", "Seller"];

    [Fact]
    public void TryMethods_ReturnBool()
    {
        var violations = Methods()
            .Where(m => m.Method.Name.StartsWith("Try", StringComparison.Ordinal))
            .Where(m => m.Method.ReturnType != typeof(bool) && m.Method.ReturnType != typeof(Task<bool>))
            .Select(m => m.Name);

        Assert.Empty(violations);
    }

    [Fact]
    public void MethodNames_DoNotRepeatTheEntityName()
    {
        // The role scope (For{Role}) is not part of the check: ForSeller in ISellerRepository would be valid
        var violations = Methods()
            .Where(m => m.Method.Name.Split("For")[0].Contains(Entity(m.Repository), StringComparison.Ordinal))
            .Select(m => m.Name);

        Assert.Empty(violations);
    }

    [Fact]
    public void AddAndDelete_AreSynchronous()
    {
        var violations = Methods()
            .Where(m => m.Method.Name is "Add" or "AddRange" or "Delete")
            .Where(m => m.Method.ReturnType != typeof(void))
            .Select(m => m.Name);

        Assert.Empty(violations);
    }

    [Fact]
    public void Repositories_HaveNoUpdateMethod()
    {
        var violations = Methods()
            .Where(m => m.Method.Name.StartsWith("Update", StringComparison.Ordinal))
            .Select(m => m.Name);

        Assert.Empty(violations);
    }

    [Fact]
    public void WriteReads_ReturnTheEntity()
    {
        var violations = Methods()
            .Where(m => m.Method.Name.StartsWith("GetBy", StringComparison.Ordinal) || m.Method.Name.StartsWith("GetFor", StringComparison.Ordinal))
            .Where(m => TaskResult(m.Method)?.Namespace != "Ecommerce.Domain.Entities")
            .Select(m => m.Name);

        Assert.Empty(violations);
    }

    [Fact]
    public void DisplayReads_ReturnADto()
    {
        var violations = Methods()
            .Where(m => m.Method.Name.StartsWith("GetDetail", StringComparison.Ordinal) || m.Method.Name.StartsWith("Search", StringComparison.Ordinal))
            .Where(m => TaskResult(m.Method)?.Namespace?.StartsWith("Ecommerce.Application.DTOs", StringComparison.Ordinal) != true)
            .Select(m => m.Name);

        Assert.Empty(violations);
    }

    [Fact]
    public void RoleScopedMethods_RequireTheRoleParameter()
    {
        var violations = new List<string>();
        foreach (var (_, method, name) in Methods())
        {
            var scope = ForRoleRegex().Match(method.Name);
            if (!scope.Success)
                continue;

            foreach (var role in scope.Groups[1].Value.Split("Or"))
            {
                var parameterName = $"{char.ToLowerInvariant(role[0])}{role[1..]}Id";
                var parameter = method.GetParameters().FirstOrDefault(p => p.Name == parameterName);
                if (!_roles.Contains(role))
                    violations.Add($"{name}: unknown role {role}");
                else if (parameter is null || parameter.HasDefaultValue)
                    violations.Add($"{name}: no required {parameterName} parameter");
            }
        }

        Assert.Empty(violations);
    }

    [Fact]
    public void AccessScope_IsNotAColumnFilter()
    {
        var violations = Methods()
            .Where(m => ColumnScopeRegex().IsMatch(m.Method.Name))
            .Select(m => m.Name);

        Assert.Empty(violations);
    }

    private static IEnumerable<(Type Repository, MethodInfo Method, string Name)> Methods() =>
        Assemblies.RepositoryInterfaces.SelectMany(r => r.GetMethods().Select(m => (r, m, $"{r.Name}.{m.Name}")));

    private static string Entity(Type repository) => repository.Name[1..^"Repository".Length];

    // The T of a Task<T> (or the type itself), with Nullable<T> and generic wrappers (PagedResult<T>) kept as they are
    private static Type? TaskResult(MethodInfo method) =>
        method.ReturnType.IsGenericType && method.ReturnType.GetGenericTypeDefinition() == typeof(Task<>)
            ? method.ReturnType.GetGenericArguments()[0]
            : null;

    [GeneratedRegex(@"For((?:[A-Z][a-z]+)(?:Or[A-Z][a-z]+)*)Async$")]
    private static partial Regex ForRoleRegex();

    [GeneratedRegex(@"By\w*And(User|Customer|Seller)Id")]
    private static partial Regex ColumnScopeRegex();
}
