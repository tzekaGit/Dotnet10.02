using System.Net;
using Dotnet10.Application.Common.Extensions;
using Dotnet10.Application.Common.Models;
using Microsoft.AspNetCore.Diagnostics;
using Message = Dotnet10.Application.Common.Models.Message;

namespace Dotnet10.Api.Infrastructure;

public static class ExceptionHandlingExtensions
{
    /// <summary>
    ///  Extend the Global Exception Handling   
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder app)
    {
        app.UseExceptionHandler(new ExceptionHandlerOptions
        {
            AllowStatusCode404Response = true,
            ExceptionHandler = async context =>
            {
                var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
                var isDevelopment = context.RequestServices.GetRequiredService<IHostEnvironment>().IsDevelopment();

                // Only expected, intentionally-worded exceptions expose their message.
                // Anything else is logged by the framework and returned as a generic 500 outside Development.
                var (status, description) = exception switch
                {
                    AlreadyExistsException ex => (StatusCodes.Status409Conflict, ex.Message),
                    NotFoundException ex => (StatusCodes.Status404NotFound, ex.Message),
                    _ => (StatusCodes.Status500InternalServerError,
                          isDevelopment ? exception?.Message ?? string.Empty : "An unexpected error occurred.")
                };

                context.Response.StatusCode = status;
                await context.Response.WriteAsJsonAsync(new Result<int>
                {
                    Status = (HttpStatusCode)status,
                    Success = false,
                    Messages = [new Message { Description = description, Type = MessageType.Error }]
                });
            }
        });

        return app;
    }
}
