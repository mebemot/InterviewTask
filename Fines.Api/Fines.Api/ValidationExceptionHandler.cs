using Fines.Core.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Fines.Api;

/// <summary>
/// Maps application-layer <see cref="ValidationException"/>s to a 400 Bad Request
/// with a ProblemDetails body. Other exceptions are left for the default handler.
/// </summary>
public class ValidationExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public ValidationExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ValidationException validationException)
        {
            return false;
        }

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

        // Write through IProblemDetailsService rather than serialising by hand, so the
        // response shares one contract with framework-produced ProblemDetails: content
        // negotiation, traceId/instance enrichment, type defaults and any registered
        // CustomizeProblemDetails callback all apply. If it cannot write (e.g. no
        // matching formatter) it returns false and the exception propagates loudly.
        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = validationException,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid request",
                Detail = validationException.Message
            }
        });
    }
}
