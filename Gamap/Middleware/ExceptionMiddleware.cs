using FluentValidation;
using GameStore.Core.Wrappers;

namespace GameStore.Api.Middleware;

public class ExceptionMiddleware
{
#region Fields

    private readonly RequestDelegate _next;

#endregion
#region Constructor




    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

#endregion
#region Public Methods




    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            var errors = ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail("Validation failed", errors));
        }
        catch (Exception)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail("Something went wrong"));
        }
    }



#endregion
}
