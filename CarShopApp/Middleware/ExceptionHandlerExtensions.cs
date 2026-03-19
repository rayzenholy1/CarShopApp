using System.Net;
using CarShopApp.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CarShopApp.Middleware;

public static class ExceptionHandlerExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
    {
        app.UseExceptionHandler(errApp =>
        {
            errApp.Run(async context =>
            {
                var ex = context.Features.Get<IExceptionHandlerFeature>()?.Error;
                if (ex is null) return;

                var traceId = System.Diagnostics.Activity.Current?.Id ?? context.TraceIdentifier;

                var (code, title) = ex switch
                {
                    ValidationAppException   => (HttpStatusCode.BadRequest,         "Validation Failed"),
                    ArgumentException        => (HttpStatusCode.BadRequest,         "Bad Request"),
                    ConflictException        => (HttpStatusCode.Conflict,           "Conflict"),
                    UnauthorizedAppException => (HttpStatusCode.Unauthorized,       "Unauthorized"),
                    ForbiddenException       => (HttpStatusCode.Forbidden,          "Forbidden"),
                    KeyNotFoundException     => (HttpStatusCode.NotFound,           "Not Found"),
                    _                        => (HttpStatusCode.InternalServerError,"Internal Server Error")
                };

                context.Response.ContentType = "application/problem+json";
                context.Response.StatusCode  = (int)code;

                if (ex is ValidationAppException vex)
                {
                    var vp = new ValidationProblemDetails(
                        vex.Errors.ToDictionary(k => k.Key, v => v.Value))
                    {
                        Type = $"https://httpstatuses.com/{(int)code}",
                        Title = title, Status = (int)code,
                        Instance = context.Request.Path
                    };
                    vp.Extensions["traceId"] = traceId;
                    await context.Response.WriteAsJsonAsync(vp);
                    return;
                }

                var problem = new ProblemDetails
                {
                    Type     = $"https://httpstatuses.com/{(int)code}",
                    Title    = title, Status = (int)code,
                    Detail   = code == HttpStatusCode.InternalServerError
                                   ? "An unexpected error occurred." : ex.Message,
                    Instance = context.Request.Path
                };
                problem.Extensions["traceId"] = traceId;
                await context.Response.WriteAsJsonAsync(problem);
            });
        });
        return app;
    }
}
