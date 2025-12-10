using Newtonsoft.Json;

namespace CP.Warranty.Domain.Shared;

public class HttpStatusException : Exception
{
    public int StatusCode { get; }
    public string ErrorCode { get; }
    public string Message { get; }

    public HttpStatusException(string message, int statusCode = 501, string errorCode = null) : base(message)
    {
        StatusCode = statusCode;
        Message = message;
        ErrorCode = errorCode;
    }
}
/// <summary>
/// MovedPermanentlyException
/// </summary>
public class MovedPermanentlyException : Exception
{
    public int StatusCode { get; }

    public string Message { get; }
    public string ErrorCode { get; }
    public object RedirectResponse { get; set; }

    public MovedPermanentlyException(object redirectResponse, string message, string errorCode = null) : base(message)
    {
        Message = message;
        RedirectResponse = redirectResponse;
        StatusCode = 301;
        ErrorCode = errorCode;
    }
}
/// <summary>
/// Object lỗi trả về Client 
/// </summary>
public class ExceptionContent
{
    public string ErrorCode { get; set; }
    public string Message { get; set; }
    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public object RedirectResponse { get; set; }

    public ErrorContent Error { get; set; }
}

public class ErrorContent 
{
    public string Code { get; set; }
    public string Message { get; set; }
    public string Details { get; set; }
    public string ValidationErrors { get; set; }
    
}

public class HttpResponseCustomizeException : Exception
{
    public int StatusCode { get; }
    public object Value { get; }

    public HttpResponseCustomizeException(int statusCode, object value)
    {
        StatusCode = statusCode;
        Value = value;
    }
}
