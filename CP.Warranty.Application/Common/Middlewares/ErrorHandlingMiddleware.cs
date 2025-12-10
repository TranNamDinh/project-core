using CP.Warranty.Domain.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Application.Common.Middlewares;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception e)
        {
            await HandleException(context, e);
        }
    }

    private Task HandleException(HttpContext context, Exception exception)
    {
        var code = (int)HttpStatusCode.InternalServerError;
        var message = "Đã xảy ra lỗi trong quá trình xử lý";
        string errorCode = null;
        object redirectResponse = null;

        switch (exception)
        {
            case HttpStatusException ex:
                code = (int)ex.StatusCode;
                message = ex.Message;
                errorCode = ex.ErrorCode;
                break;
            case FluentValidation.ValidationException ex:
                code = (int)HttpStatusCode.BadRequest;
                message = ex.Message;
                errorCode = ((int)HttpStatusCode.BadRequest).ToString();
                break;
            //case ApplicationException ex:
            //    code = (int)HttpStatusCode.BadRequest;
            //    message = ex.Message;
            //    errorCode = ((int)HttpStatusCode.BadRequest).ToString();
            //    break;
            case UnauthorizedAccessException ex:
                code = (int)HttpStatusCode.Unauthorized;
                message = ex.Message;
                errorCode = ((int)HttpStatusCode.Unauthorized).ToString();
                break;
            case MovedPermanentlyException ex:
                code = ex.StatusCode;
                message = ex.Message;
                errorCode = ex.ErrorCode;
                redirectResponse = ex.RedirectResponse;
                break;
        }
        _logger.LogError(exception, $"Lỗi : {exception.Message}" );
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = code;
        var excContent = new ExceptionContent()
        {
            Message = message,
            ErrorCode = errorCode,
            RedirectResponse = redirectResponse, // Chỉ trả về RedirectResponse nếu là lỗi 301
            Error = new ErrorContent
            {
                Code = errorCode,
                Message = message
            }
        };
        return context.Response.WriteAsync(JsonConvert.SerializeObject(excContent));
    }
}
