namespace Ecommerce.ArchitectureTests;

// The failure carries the rule, its source and the fix: the sensor also works as the guide (ADR 0032).
// Assert.Fail keeps the whole message; Assert.Empty would truncate long violations
public static class ArchitectureAssert
{
    public static void NoViolations(IEnumerable<string> violations, string rule, string fix)
    {
        var list = violations.ToList();
        if (list.Count == 0)
            return;

        Assert.Fail($"{rule}\nFix: {fix}\nViolations:\n{string.Join('\n', list.Select(v => $"- {v}"))}");
    }
}
