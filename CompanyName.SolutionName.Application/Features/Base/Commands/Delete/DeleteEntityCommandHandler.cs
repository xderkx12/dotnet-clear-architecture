using Ardalis.Result;
using CompanyName.SolutionName.Application.Common.Interfaces.Services;
using CompanyName.SolutionName.Domain.Entities;
using MediatR;

namespace CompanyName.SolutionName.Application.Features.Base.Commands.Delete
{
    internal class DeleteEntityCommandHandler<TId, TEnity>(
        IDeleteService<TId, TEnity> deleteService
        )
        : IRequestHandler<DeleteEntityCommand<TId, TEnity>, Result<DeleteEntityCommandResponse>>
        where TId : IComparable<TId>
        where TEnity : BaseEntity<TId>
    {
        public async Task<Result<DeleteEntityCommandResponse>> Handle(DeleteEntityCommand<TId, TEnity> request, CancellationToken cancellationToken)
        {
            try
            {
                var deleteEntityId = request.Id;
                await deleteService.DeleteAsync(deleteEntityId);

                return Result<DeleteEntityCommandResponse>.Success(new());
            }
            catch (Exception ex) 
            {
                return Result<DeleteEntityCommandResponse>.Error(ex.Message);  
            }
        }
    }
}
