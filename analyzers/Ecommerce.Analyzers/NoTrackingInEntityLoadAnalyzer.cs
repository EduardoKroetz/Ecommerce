using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;

namespace Ecommerce.Analyzers;

// A method that loads an entity to change it (GetBy*/GetFor* returning an entity) never uses AsNoTracking: the change
// would not be saved and the concurrency version would not be checked (Conventions, "Gravação e tracking"; ADR 0023).
// Reads for display (GetDetail*, Search*) and entities only consulted (GetList*) keep AsNoTracking
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NoTrackingInEntityLoadAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "ECOM0001";

    private static readonly string[] _entityLoadPrefixes = ["GetBy", "GetFor"];
    private static readonly string[] _noTrackingMethods = ["AsNoTracking", "AsNoTrackingWithIdentityResolution"];

    private static readonly DiagnosticDescriptor _rule = new(
        DiagnosticId,
        title: "A method that loads an entity to change it does not use AsNoTracking",
        messageFormat: "'{0}' loads the entity to change it: remove {1}, or the change is not saved and the concurrency version is not checked (ADR 0023)",
        category: "Ecommerce",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "GetBy* and GetFor* load the entity with tracking, so SaveChanges writes the changed columns and checks the concurrency version. A read for display is GetDetail* or Search* and returns a DTO; an entity only consulted is read by GetList*.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [_rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterCompilationStartAction(start =>
        {
            // Without EF Core or the domain in the compilation there is nothing to check
            var queryableExtensions = start.Compilation.GetTypeByMetadataName("Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions");
            var baseEntity = start.Compilation.GetTypeByMetadataName("Ecommerce.Domain.Entities.BaseEntity");
            if (queryableExtensions is null || baseEntity is null)
                return;

            start.RegisterOperationAction(c => AnalyzeInvocation(c, queryableExtensions, baseEntity), OperationKind.Invocation);
        });
    }

    private static void AnalyzeInvocation(OperationAnalysisContext context, INamedTypeSymbol queryableExtensions, INamedTypeSymbol baseEntity)
    {
        var invocation = (IInvocationOperation)context.Operation;
        var called = invocation.TargetMethod;
        if (!_noTrackingMethods.Contains(called.Name) || !SymbolEqualityComparer.Default.Equals(called.ContainingType, queryableExtensions))
            return;

        var method = EnclosingMethod(context.ContainingSymbol);
        if (method is null || !IsEntityLoad(method, baseEntity))
            return;

        context.ReportDiagnostic(Diagnostic.Create(_rule, CallLocation(invocation), method.Name, called.Name));
    }

    // The method that declares the code, also when the call is inside a lambda or a local function
    private static IMethodSymbol? EnclosingMethod(ISymbol symbol)
    {
        var current = symbol as IMethodSymbol;
        while (current is { MethodKind: MethodKind.AnonymousFunction or MethodKind.LocalFunction })
            current = current.ContainingSymbol as IMethodSymbol;

        return current;
    }

    private static bool IsEntityLoad(IMethodSymbol method, INamedTypeSymbol baseEntity)
    {
        if (!_entityLoadPrefixes.Any(p => method.Name.StartsWith(p, StringComparison.Ordinal)))
            return false;

        // Task<T> and ValueTask<T> are unwrapped: the entity is the T
        var returned = method.ReturnType is INamedTypeSymbol { IsGenericType: true, Name: "Task" or "ValueTask" } task
            ? task.TypeArguments[0]
            : method.ReturnType;

        return InheritsFrom(returned, baseEntity);
    }

    private static bool InheritsFrom(ITypeSymbol type, INamedTypeSymbol baseType)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (SymbolEqualityComparer.Default.Equals(current, baseType))
                return true;
        }

        return false;
    }

    // From the method name to the closing parenthesis: AsNoTracking(), not the whole query before it
    private static Location CallLocation(IInvocationOperation invocation)
    {
        var syntax = invocation.Syntax;
        if (syntax is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax memberAccess })
            return Location.Create(syntax.SyntaxTree, TextSpan.FromBounds(memberAccess.Name.SpanStart, syntax.Span.End));

        return syntax.GetLocation();
    }
}
