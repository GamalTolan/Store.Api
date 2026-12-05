using Microsoft.AspNetCore.Mvc;
using Store.Api.Models;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Reposirories;

namespace Store.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApiControllerBase : ControllerBase
{

    protected ActionResult<ApiResponse<IReadOnlyList<T>>> FromPagedResult<T>(Result<PagedResult<T>> result , int pageNumber , int pageSize ,string successMessage)
     => result.IsSuccess ?
        Success(result.Value.Items, successMessage, new PaginationMeta(pageNumber, pageSize, result.Value.TotalCount))
        : Problem(result);

    protected ActionResult<ApiResponse<T>> Success<T>(T data, string? message = null, PaginationMeta? paginationMeta = null)
    {
        return Ok(ApiResponse<T>.Ok(data, HttpContext.TraceIdentifier, message, paginationMeta));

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
   
    protected ActionResult <ApiResponse<T>> FromResult<T>(Result<T> result, string? message =null ,PaginationMeta? paginationMeta = null)
    {
        return result.IsSuccess ? Success<T>(result.Value, message, paginationMeta) : Problem(result);
    }
    protected ActionResult<ApiResponse> FromResult(
    Result result,
    string? message = null)
    {
        if (result.IsFailure)
            return Problem(result);

        return Ok(ApiResponse.Ok(
            HttpContext.TraceIdentifier,
            message));
    }

}
