using ParkNow.Model.Messages;
using ParkNow.Services.Messaging;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ParkNow.Model.Exceptions;

namespace ParkNow.WebAPI.Filters;

/// <summary>
/// Maps exceptions to HTTP status codes and a standard body: { message, errors }.
/// Internal details are logged on the server and never returned to the client.
/// </summary>
public class ExceptionFilter : ExceptionFilterAttribute
{
    private const string GenericServerError = "Došlo je do greške na serveru. Pokušajte ponovo kasnije.";

    private readonly ILogger<ExceptionFilter> _logger;
    private readonly IMessagePublisher _publisher;

    public ExceptionFilter(ILogger<ExceptionFilter> logger, IMessagePublisher publisher)
    {
        _logger = logger;
        _publisher = publisher;
    }

    public override void OnException(ExceptionContext context)
    {
        var errors = new Dictionary<string, List<string>>();
        HttpStatusCode status;

        switch (context.Exception)
        {
            case FluentValidation.ValidationException validation:
                foreach (var group in validation.Errors.GroupBy(e => e.PropertyName ?? string.Empty))
                {
                    errors[group.Key] = group.Select(e => e.ErrorMessage).ToList();
                }
                status = HttpStatusCode.BadRequest;
                _logger.LogWarning("Validation failed on {Path}: {Errors}", context.HttpContext.Request.Path, errors);
                break;

            case ClientException client:
                errors["clientError"] = new List<string> { client.Message };
                status = HttpStatusCode.BadRequest;
                _logger.LogWarning("Business rule on {Path}: {Message}", context.HttpContext.Request.Path, client.Message);
                break;

            case NotFoundException notFound:
                errors["notFound"] = new List<string> { notFound.Message };
                status = HttpStatusCode.NotFound;
                _logger.LogInformation("Not found on {Path}: {Message}", context.HttpContext.Request.Path, notFound.Message);
                break;

            case UnauthorizedException unauthorized:
                errors["unauthorized"] = new List<string> { unauthorized.Message };
                status = HttpStatusCode.Unauthorized;
                _logger.LogWarning("Unauthorized on {Path}: {Message}", context.HttpContext.Request.Path, unauthorized.Message);
                break;

            case ForbiddenException forbidden:
                errors["forbidden"] = new List<string> { forbidden.Message };
                status = HttpStatusCode.Forbidden;
                _logger.LogWarning("Forbidden on {Path}: {Message}", context.HttpContext.Request.Path, forbidden.Message);
                break;

            default:
                errors["serverError"] = new List<string> { GenericServerError };
                status = HttpStatusCode.InternalServerError;
                _logger.LogError(
                    context.Exception,
                    "Unhandled exception on {Method} {Path}, user {User}, trace {TraceId}",
                    context.HttpContext.Request.Method,
                    context.HttpContext.Request.Path,
                    context.HttpContext.User.Identity?.Name ?? "anonymous",
                    context.HttpContext.TraceIdentifier);
                NotifyAdministrator(context);
                break;
        }

        var message = errors.Values.SelectMany(v => v).FirstOrDefault() ?? GenericServerError;

        context.Result = new JsonResult(new { message, errors })
        {
            StatusCode = (int)status
        };
        context.ExceptionHandled = true;
    }

    /// <summary>The Worker e-mails the administrator; a broker failure only gets logged.</summary>
    private void NotifyAdministrator(ExceptionContext context)
    {
        var message = new ServerErrorOccurred
        {
            OccurredAt = DateTime.UtcNow,
            Method = context.HttpContext.Request.Method,
            Path = context.HttpContext.Request.Path,
            User = context.HttpContext.User.Identity?.Name ?? "anonymous",
            TraceId = context.HttpContext.TraceIdentifier,
            ExceptionType = context.Exception.GetType().Name
        };

        _ = Task.Run(async () =>
        {
            try
            {
                await _publisher.PublishAsync(message);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "ServerErrorOccurred was not published");
            }
        });
    }
}
