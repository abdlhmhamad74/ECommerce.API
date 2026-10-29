using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Baskets;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiBaseController : ControllerBase
    {
        public static ActionResult<T>ToActionResult<T>(Result<T> results)
        {
            if (results .IsSuccess)
            {
                return new OkObjectResult(results.Data);
            }
            else
            {
                return ToProblem(results.Errors);
            }
        }
        protected static ObjectResult ToProblem(IReadOnlyList<Errors>errors)
        {
            var firstError = errors[0];
            var statusCode = firstError.ErrorType switch
            {
                ErrorType.Notfound => StatusCodes.Status404NotFound,
                ErrorType.validation => StatusCodes.Status400BadRequest,
                ErrorType.conflict => StatusCodes.Status409Conflict,
                ErrorType.unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError
            };
            var problem= new ProblemDetails
            {
                Status = statusCode,
                Title = firstError.Code,
                Detail = firstError.Description,
                Extensions = { ["errors"] = errors }

            };

            return new ObjectResult(problem) { StatusCode = statusCode };
        }
        
    }
}
