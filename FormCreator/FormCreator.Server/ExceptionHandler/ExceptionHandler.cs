using Domain.ViewModels.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        int statusCode = 500;
        string message = "Unhandled Exception";

        if (context.Exception is AppException appEx)
        {
            message = string.Join(",", appEx.ErrorMessages.Distinct());
        }

        context.Result = new JsonResult(new { message })
        {
            StatusCode = statusCode
        };
        context.ExceptionHandled = true;
    }
}