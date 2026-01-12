using MediatR;

namespace CompanyName.SolutionName.Application.Core
{
    public interface ICommand<out TResponse> : IRequest<TResponse>
    {
    }
}
