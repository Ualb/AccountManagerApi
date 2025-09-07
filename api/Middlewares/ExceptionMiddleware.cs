using System.Net;
using System.Text.Json;

namespace api.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ocurrió un error inesperado");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        int statusCode = (int)HttpStatusCode.InternalServerError;
        string message = "Ocurrió un error inesperado en el servidor";

        switch (exception.Message)
        {
            case "ACCOUNT_HAS_ALREADY_BEEN_ADDED":
                statusCode = StatusCodes.Status400BadRequest;
                message = "La cuenta ya ha sido agregada previamente.";
                break;
            case "ACCOUNT_NOT_FOUND":
                statusCode = StatusCodes.Status404NotFound;
                message = "La cuenta no existe.";
                break;
            case "INSUFFICIENT_FUNDS":
                statusCode = StatusCodes.Status400BadRequest;
                message = "Saldo insuficiente para completar la operación.";
                break;
            case "NO_AVAILABLE_WITH_DIFFERENCE_CURRENCY":
                statusCode = StatusCodes.Status400BadRequest;
                message = "No se puede realizar la transacción debido a diferencias de moneda.";
                break;
            case "TRANSACTION_NOT_COMMITED":
                statusCode = StatusCodes.Status500InternalServerError;
                message = "No se pudo confirmar la transacción.";
                break;
        }

        var response = new ErrorResponse
        {
            StatusCode = statusCode,
            Message = message,
            Details = exception.Message
        };

        string jsonResponse = JsonSerializer.Serialize(response);
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        return context.Response.WriteAsync(jsonResponse);
    }
}

public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; }
    public string? Details { get; set; }
}