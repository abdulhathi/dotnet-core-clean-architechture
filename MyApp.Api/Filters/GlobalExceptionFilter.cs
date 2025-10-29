// Example placeholder for custom filters (not wired by default)
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MyApp.Api.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var response = new { error = context.Exception.Message };
        context.Result = new ObjectResult(response) { StatusCode = 500 };
    }
}
