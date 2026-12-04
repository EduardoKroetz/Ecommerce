using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Ecommerce.Application.DTOs;

namespace Ecommerce.ArchitectureTests;

// DTO naming and shape (Conventions, "Nomenclatura de DTOs"; ADR 0020)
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

        ArchitectureAssert.NoViolations(
            violations,
            rule: "DTOs are named Request (body), Query (query string) or Response (Conventions, \"Nomenclatura de DTOs\").",
            fix: "Rename to {Action}{Resource}Request, {Action}{Resource}Query or {Resource}Response. PagedResult<T> is the only envelope.");
    }

    [Fact]
    public void DtoNames_HaveNoForbiddenPart()
    {
        var violations = Assemblies.Dtos
            .Where(t => ForbiddenNameRegex().IsMatch(t.Name))
            .Select(t => t.Name);

        ArchitectureAssert.NoViolations(
            violations,
            rule: "DTO names have no Dto suffix, no Detail variant and no HTTP or read verb (Conventions, \"Nomenclatura de DTOs\").",
            fix: "Name the input by the business action (CreateProductRequest, never PostProductRequest) and the representation by the resource (ProductResponse, for detail and list). Each operation has its own input, never an Upsert.");
    }

    [Fact]
    public void Dtos_LiveInTheFolderOfTheirAggregate()
    {
        var folders = Assemblies.AggregateRoots.Select(t => Plural(t.Name)).Concat(_nonAggregateFolders).ToHashSet();

        var violations = Assemblies.Dtos
            .Where(t => t.Namespace == RootNamespace
                ? !_rootTypes.Contains(t)
                : !folders.Contains(t.Namespace![(RootNamespace.Length + 1)..]))
            .Select(t => t.FullName ?? t.Name);

        ArchitectureAssert.NoViolations(
            violations,
            rule: "DTOs live in DTOs/{aggregate root in plural}/; only PagedResult and PaginationQuery are at the root (Conventions, \"Nomenclatura de DTOs\").",
            fix: "Move the DTO to the folder of its aggregate (DTOs/Orders/), with the namespace matching the folder. Never create Common/ or Shared/.");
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

        ArchitectureAssert.NoViolations(
            violations,
            rule: "Responses are only data, with required properties (ADR 0020).",
            fix: "Mark each property required and move the logic to the projection (Infra/Projections) or to the service.");
    }

    private static string Plural(string name) =>
        name.EndsWith('y') ? $"{name[..^1]}ies" : $"{name}s";

    [GeneratedRegex("(Request|Response|Query)$")]
    private static partial Regex SuffixRegex();

    [GeneratedRegex("Dto$|Detail|^(Get|Post|Put|Patch|Upsert)[A-Z]")]
    private static partial Regex ForbiddenNameRegex();
}
