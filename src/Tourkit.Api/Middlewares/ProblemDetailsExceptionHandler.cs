using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Tourkit.Api.Common;

namespace Tourkit.Api.Middlewares;

/// <summary>
/// Biến mọi exception chưa bắt thành response chuẩn ProblemDetails (RFC 9457, application/problem+json):
///   - InvalidImplException → 400, kèm danh sách impl hợp lệ trong "allowedImpls".
///   - Exception khác       → 500; chỉ ở Development mới kèm thông điệp lỗi, không bao giờ lộ stack trace.
/// </summary>
public sealed class ProblemDetailsExceptionHandler(
    IProblemDetailsService problemDetailsService,
    IHostEnvironment environment,
    ILogger<ProblemDetailsExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails problem;

        if (exception is InvalidImplException invalidImpl)
        {
            problem = new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid impl",
                Detail = invalidImpl.Message,
            };
            problem.Extensions["allowedImpls"] = invalidImpl.Allowed;
        }
        else
        {
            logger.LogError(exception, "Unhandled exception");
            problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred",
                Detail = environment.IsDevelopment() ? exception.Message : null,
            };
        }

        httpContext.Response.StatusCode = problem.Status.Value;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        });
    }
}
