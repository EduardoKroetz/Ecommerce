using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;

namespace Ecommerce.Analyzers.Tests;

public class NoTrackingInEntityLoadAnalyzerTests
{
    // The EF Core and domain types the analyzer looks for, declared in the test code: no EF Core package needed
    private const string Stubs = """
        #nullable enable
        using System.Collections.Generic;
        using System.Linq;
        using System.Threading.Tasks;
        using Ecommerce.Domain.Entities;
        using Microsoft.EntityFrameworkCore;

        namespace Microsoft.EntityFrameworkCore
        {
            public static class EntityFrameworkQueryableExtensions
            {
                public static IQueryable<T> AsNoTracking<T>(this IQueryable<T> source) where T : class => source;
                public static IQueryable<T> AsNoTrackingWithIdentityResolution<T>(this IQueryable<T> source) where T : class => source;
                public static Task<T?> FirstOrDefaultAsync<T>(this IQueryable<T> source) => Task.FromResult(source.FirstOrDefault());
                public static Task<List<T>> ToListAsync<T>(this IQueryable<T> source) => Task.FromResult(source.ToList());
            }
        }

        namespace Ecommerce.Domain.Entities
        {
            public abstract class BaseEntity { public int Id { get; protected set; } }
            public class Order : BaseEntity { public int CustomerId { get; private set; } }
        }

        public class OrderResponse { public int Id { get; set; } }

        """;

    [Fact]
    public async Task Analyze_AsNoTrackingInEntityLoad_IsReported()
    {
        const string Code = """
            public class OrderRepository(IQueryable<Order> orders)
            {
                public async Task<Order?> GetByIdAsync(int id)
                {
                    return await orders
                        .{|#0:AsNoTracking()|}
                        .FirstOrDefaultAsync();
                }
            }
            """;

        await VerifyAsync(Code, Expected("GetByIdAsync", "AsNoTracking"));
    }

    [Fact]
    public async Task Analyze_AsNoTrackingWithIdentityResolutionInRoleScopedLoad_IsReported()
    {
        const string Code = """
            public class OrderRepository(IQueryable<Order> orders)
            {
                public async Task<Order?> GetForCustomerAsync(int customerId)
                {
                    return await orders.Where(o => o.CustomerId == customerId).{|#0:AsNoTrackingWithIdentityResolution()|}.FirstOrDefaultAsync();
                }
            }
            """;

        await VerifyAsync(Code, Expected("GetForCustomerAsync", "AsNoTrackingWithIdentityResolution"));
    }

    [Fact]
    public async Task Analyze_AsNoTrackingInListRead_IsNotReported()
    {
        const string Code = """
            public class OrderRepository(IQueryable<Order> orders)
            {
                public async Task<List<Order>> GetListByIdsAsync(IEnumerable<int> ids)
                {
                    return await orders.AsNoTracking().Where(o => ids.Contains(o.Id)).ToListAsync();
                }
            }
            """;

        await VerifyAsync(Code);
    }

    [Fact]
    public async Task Analyze_AsNoTrackingInDisplayRead_IsNotReported()
    {
        const string Code = """
            public class OrderRepository(IQueryable<Order> orders)
            {
                public async Task<OrderResponse?> GetDetailByIdAsync(int id)
                {
                    return await orders.AsNoTracking().Where(o => o.Id == id).Select(o => new OrderResponse { Id = o.Id }).FirstOrDefaultAsync();
                }
            }
            """;

        await VerifyAsync(Code);
    }

    [Fact]
    public async Task Analyze_EntityLoadWithTracking_IsNotReported()
    {
        const string Code = """
            public class OrderRepository(IQueryable<Order> orders)
            {
                public async Task<Order?> GetByIdAsync(int id)
                {
                    return await orders.Where(o => o.Id == id).FirstOrDefaultAsync();
                }
            }
            """;

        await VerifyAsync(Code);
    }

    // The way OrderRepository applies the role scope: the query goes through a helper method
    [Fact]
    public async Task Analyze_AsNoTrackingInsideAnArgument_IsReported()
    {
        const string Code = """
            public class OrderRepository(IQueryable<Order> orders)
            {
                public async Task<Order?> GetForCustomerAsync(int customerId)
                {
                    return await ForCustomer(orders.{|#0:AsNoTracking()|}, customerId).FirstOrDefaultAsync();
                }

                private static IQueryable<Order> ForCustomer(IQueryable<Order> query, int customerId) => query.Where(o => o.CustomerId == customerId);
            }
            """;

        await VerifyAsync(Code, Expected("GetForCustomerAsync", "AsNoTracking"));
    }

    private static DiagnosticResult Expected(string method, string call) =>
        CSharpAnalyzerVerifier<NoTrackingInEntityLoadAnalyzer, DefaultVerifier>.Diagnostic().WithLocation(0).WithArguments(method, call);

    private static async Task VerifyAsync(string code, params DiagnosticResult[] expected)
    {
        var test = new CSharpAnalyzerTest<NoTrackingInEntityLoadAnalyzer, DefaultVerifier>
        {
            TestCode = Stubs + code,
            ReferenceAssemblies = ReferenceAssemblies.Net.Net80,
        };
        test.ExpectedDiagnostics.AddRange(expected);

        await test.RunAsync();
    }
}
