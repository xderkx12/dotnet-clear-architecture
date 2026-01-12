using CompanyName.SolutionName.Application.Common.Interfaces.Services;
using MediatR;

namespace CompanyName.SolutionName.Application.Behaviors
{
    internal class TransactionBehavior<TRequest, TResponse>(ITransactionService transactionService) : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            await transactionService.BeginTransactionAsync(cancellationToken);

            try
            {
                var response = await next();

                await transactionService.CommitTransactionAsync(cancellationToken);

                return response;
            }
            catch (Exception)
            {
                await transactionService.RollbackTransactionAsync(cancellationToken);

                throw;
            }
        }
    }
}
