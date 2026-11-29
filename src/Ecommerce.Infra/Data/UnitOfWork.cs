using System.Diagnostics.CodeAnalysis;
using Ecommerce.Application.Interfaces.Infra;
using Microsoft.EntityFrameworkCore.Storage;

namespace Ecommerce.Infra.Data;

public class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    [SuppressMessage("ApiDesign", "RS0030:Do not use banned APIs", Justification = "The single write point: SaveChanges is banned everywhere else (ADR 0020)")]
    public Task SaveChangesAsync() => dbContext.SaveChangesAsync();

    public async Task<ITransaction> BeginTransactionAsync()
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();

        return new EfTransaction(transaction);
    }

    private sealed class EfTransaction(IDbContextTransaction transaction) : ITransaction
    {
        public Task CommitAsync() => transaction.CommitAsync();

        public Task RollbackAsync() => transaction.RollbackAsync();

        public ValueTask DisposeAsync() => transaction.DisposeAsync();
    }
}
