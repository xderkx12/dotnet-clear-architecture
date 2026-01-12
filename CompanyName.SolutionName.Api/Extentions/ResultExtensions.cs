using Ardalis.Result;
using CompanyName.SolutionName.Api.Responses;
using Microsoft.AspNetCore.Mvc;

namespace CompanyName.SolutionName.Api.Extentions
{
    internal static class ResultExtensions
    {
        public static IActionResult ToActionResult(this Result result)
        {
            return result.Status switch
            {
                ResultStatus.Ok => new OkResult(),
                ResultStatus.Created => new CreatedResult(string.Empty, null),
                ResultStatus.NotFound => new NotFoundObjectResult(result.Errors),
                ResultStatus.Unauthorized => new UnauthorizedResult(),
                ResultStatus.Forbidden => new ForbidResult(),
                ResultStatus.Invalid => new BadRequestObjectResult(result.Errors),
                ResultStatus.Error => new ObjectResult(result.Errors) { StatusCode = 500 },
                _ => new ObjectResult(result.Errors) { StatusCode = 500 }
            };
        }

        public static IActionResult ToActionResult<T>(this Result<T> result)
        {
            var response = new ApiResponse<T>
            {
                Success = result.IsSuccess,
                StatusCode = result.Status switch
                {
                    ResultStatus.Ok => 200,
                    ResultStatus.Created => 201,
                    ResultStatus.NotFound => 404,
                    ResultStatus.Unauthorized => 401,
                    ResultStatus.Forbidden => 403,
                    ResultStatus.Invalid => 400,
                    ResultStatus.Error => 500,
                    _ => 500
                },
                Message = result.IsSuccess ? null : "An error occurred",
                Errors = result.IsSuccess ? null : result.Errors,
                Data = result.IsSuccess ? result.Value : default
            };

            return new ObjectResult(response) { StatusCode = response.StatusCode };
        }
    }
}
