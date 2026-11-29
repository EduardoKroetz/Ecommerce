using System.Reflection;
using System.Text.RegularExpressions;
using Ecommerce.IntegrationTests.Fixtures;

namespace Ecommerce.ArchitectureTests;

// Test conventions (docs/testing.md)
public partial class TestConventionTests
{
    [Fact]
    public void TestNames_FollowMethodConditionResult()
    {
        var violations = Assemblies.Tests
            .SelectMany(a => a.GetTypes())
            .SelectMany(t => t.GetMethods().Where(IsTest).Select(m => (Type: t, Method: m)))
            .Where(x => !TestNameRegex().IsMatch(x.Method.Name) || x.Method.Name.Split('_')[0].EndsWith("Async", StringComparison.Ordinal))
            .Select(x => Assemblies.Describe(x.Type, x.Method));

        ArchitectureAssert.NoViolations(
            violations,
            rule: "Test names follow {Method}_{Condition}_{Result}, the method without the Async suffix (docs/testing.md).",
            fix: "Rename, as in Create_WithoutItems_IsRejected or Cancel_WhenShipped_IsRejected. The condition is omitted for the default valid case (Create_StartsAwaitingPayment).");
    }

    [Fact]
    public void UnitTestData_IsStaticWithOptionalCreate()
    {
        var entities = Assemblies.Entities.Select(t => t.Name).ToHashSet();

        var violations = new List<string>();
        foreach (var type in Assemblies.UnitTests.GetTypes().Where(t => t.Namespace == "Ecommerce.UnitTests.TestData" && !t.IsNested))
        {
            var create = type.GetMethod("Create", BindingFlags.Public | BindingFlags.Static);
            if (!type.Name.EndsWith("TestData", StringComparison.Ordinal) || !entities.Contains(type.Name[..^"TestData".Length]))
                violations.Add($"{type.Name}: not named {{Entity}}TestData");
            if (!(type.IsAbstract && type.IsSealed))
                violations.Add($"{type.Name}: not static");
            if (create is null)
                violations.Add($"{type.Name}: no Create method");
            else if (create.GetParameters().Any(p => !p.HasDefaultValue))
                violations.Add($"{type.Name}.Create: parameters without a default value");
        }

        ArchitectureAssert.NoViolations(
            violations,
            rule: "{Entity}TestData is static, with a Create(...) whose parameters are all optional (docs/testing.md).",
            fix: "Make the class static and give every Create parameter a valid default value: the test passes only the parameter relevant to its scenario.");
    }

    [Fact]
    public void ApiTests_InheritApiTestBaseInTheApiFolder()
    {
        var violations = Assemblies.IntegrationTests.GetTypes()
            .Where(t => t.GetMethods().Any(IsTest))
            .Where(IsMisplacedApiTest)
            .Select(t => t.FullName ?? t.Name);

        ArchitectureAssert.NoViolations(
            violations,
            rule: "API tests live in Api/ and inherit ApiTestBase (docs/testing.md).",
            fix: "Move the class to Ecommerce.IntegrationTests.Api and inherit ApiTestBase. Service tests stay in Services/ and inherit IntegrationTestBase.");
    }

    // An API test outside Api/, or a test in Api/ that does not inherit ApiTestBase
    private static bool IsMisplacedApiTest(Type type)
    {
        var inApiFolder = type.Namespace == "Ecommerce.IntegrationTests.Api";
        var isApiTest = type.IsSubclassOf(typeof(ApiTestBase));

        return inApiFolder != isApiTest;
    }

    private static bool IsTest(MethodInfo method) => method.IsDefined(typeof(FactAttribute), inherit: true);

    // {Method}_{Condition}_{Result}, the condition omitted for the default valid case (docs/testing.md)
    [GeneratedRegex("^[A-Z][A-Za-z0-9]*_[A-Z][A-Za-z0-9]*(_[A-Z][A-Za-z0-9]*)?$")]
    private static partial Regex TestNameRegex();
}
