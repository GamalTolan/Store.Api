using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Domain.Common;

namespace Store.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApiControllerBase : ControllerBase
{
    protected  ActionResult<ApiResponce<T>> Sucess<T>(T data, string? message = null, PaginationMeta? paginationMeta = null)
    {
        return Ok(ApiResponce<T>.Ok(data, HttpContext.TraceIdentifier, message, paginationMeta));

    }

    protected ActionResult Problem(Result result)
    {
        var statusCode = result.Error.ErrorType switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.UnAuthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Failure => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError
        };

        var titel = result.Error.ErrorType switch
        {
            ErrorType.Validation => "Validation Error",
            ErrorType.NotFound => "Not Found",
            ErrorType.Conflict => "Conflict",
            ErrorType.UnAuthorized => "Unauthorized",
            ErrorType.Forbidden => "Forbidden",
            ErrorType.Failure => "Internal Server Error",
            _ => "Internal Server Error"

        };

        var problem = new Dictionary<string, object>
        {
            ["type"]=$"",
            ["titel"] = titel,
            ["statusCode"] = statusCode
        };

        if(result.Error.ErrorType==ErrorType.Validation)
        {
            problem["errors"] = new Dictionary<string, string[]>
            {
                [result.Error.Code]= [result.Error.ErrorMessage]
            };
        }
        else
          problem["details"] = result.Error.ErrorMessage;

        problem["traceId"] = HttpContext.TraceIdentifier;


        return new ObjectResult(problem)
        {
            StatusCode = statusCode
        };

    }
   
    protected ActionResult <ApiResponce<T>> FromResult<T>(Result<T> result, string? message =null ,PaginationMeta? paginationMeta = null)
    {
        return result.IsSuccess ? Sucess<T>(result.Value, message, paginationMeta) : Problem(result);
    }

}
