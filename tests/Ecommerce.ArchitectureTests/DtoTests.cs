using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Ecommerce.Application.DTOs;

namespace Ecommerce.ArchitectureTests;

// DTO naming and shape (Conventions, "Nomenclatura de DTOs"; ADR 0016)
public partial class DtoTests
{
    private const string RootNamespace = "Ecommerce.Application.DTOs";

    // Generic types at the root of DTOs/ (Conventions)
    private static readonly HashSet<Type> _rootTypes = [typeof(PagedResult<>), typeof(PaginationQuery)];

    // DTO folders that are not an aggregate
    private static readonly HashSet<string> _nonAggregateFolders = ["Auth"];

    [Fact]
    public void Dtos_EndWithRequestResponseOrQuery()
    {
        var violations = Assemblies.Dtos
            .Where(t => t != typeof(PagedResult<>))
            .Where(t => !SuffixRegex().IsMatch(t.Name))
            .Select(t => t.Name);

        Assert.Empty(violations);
    }

    [Fact]
    public void DtoNames_HaveNoForbiddenPart()
    {
        var violations = Assemblies.Dtos
            .Where(t => ForbiddenNameRegex().IsMatch(t.Name))
            .Select(t => t.Name);

        Assert.Empty(violations);
    }

    [Fact]
    public void Dtos_LiveInTheFolderOfTheirAggregate()
    {
        var folders = Assemblies.AggregateRoots.Select(t => Plural(t.Name)).Concat(_nonAggregateFolders).ToHashSet();

        var violations = Assemblies.Dtos
            .Where(t => t.Namespace == RootNamespace
                ? !_rootTypes.Contains(t)
                : !folders.Contains(t.Namespace![(RootNamespace.Length + 1)..]))
            .Select(t => t.FullName);

        Assert.Empty(violations);
    }

    [Fact]
    public void Responses_AreOnlyRequiredData()
    {
        var violations = new List<string>();
        foreach (var dto in Assemblies.Dtos.Where(t => t.Name.EndsWith("Response", StringComparison.Ordinal)))
        {
            violations.AddRange(dto.GetProperties()
                .Where(p => !p.IsDefined(typeof(RequiredMemberAttribute)))
                .Select(p => $"{Assemblies.Describe(dto, p)}: not required"));
            violations.AddRange(Assemblies.DeclaredMethods(dto)
                .Select(m => $"{Assemblies.Describe(dto, m)}: method in a response"));
        }

        Assert.Empty(violations);
    }

    private static string Plural(string name) =>
        name.EndsWith('y') ? $"{name[..^1]}ies" : $"{name}s";

    [GeneratedRegex("(Request|Response|Query)$")]
    private static partial Regex SuffixRegex();

    [GeneratedRegex("Dto$|Detail|^(Get|Post|Put|Patch|Upsert)[A-Z]")]
    private static partial Regex ForbiddenNameRegex();
}
