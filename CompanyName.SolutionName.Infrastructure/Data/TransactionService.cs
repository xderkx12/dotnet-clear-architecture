using CompanyName.SolutionName.Application.Common.Interfaces.Services;

namespace CompanyName.SolutionName.Infrastructure.Data
{
    internal class TransactionService(ApplicationDbContext dbContext) : ITransactionService
    {
        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (dbContext.Database.CurrentTransaction == null)
            {
                await dbContext.Database.BeginTransactionAsync(cancellationToken);
            }
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (dbContext.Database.CurrentTransaction != null)
            {
                await dbContext.Database.CommitTransactionAsync(cancellationToken);
            }
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (dbContext.Database.CurrentTransaction != null)
            {
                await dbContext.Database.RollbackTransactionAsync(cancellationToken);
            }
        }
    }
}
