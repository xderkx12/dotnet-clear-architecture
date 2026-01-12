using Ardalis.Result;
using CompanyName.SolutionName.Api.Extentions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CompanyName.SolutionName.Api.Controllers
{
    public class BaseController(IMediator _mediator) : ControllerBase
    {
        public async Task<IActionResult> HandleRequestAsync<TResponse>(IRequest<Result<TResponse>> request)
        {
            var response = await _mediator.Send(request);
            return response.ToActionResult();
        }
    }
}
