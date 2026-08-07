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
                var exception = context.Features
                    .Get<IExceptionHandlerFeature>()?.Error;

                context.Response.ContentType = "application/json";

                int status = 200;
                var errors = new List<string> { $"An unexpected error occurred, {exception?.Message}" };

                switch (exception)
                {
                    case AlreadyExistsException ex:
                        status = StatusCodes.Status409Conflict;
                        errors = new List<string> { ex.Message };
                        break;

                    case NotFoundException ex:
                        status = StatusCodes.Status404NotFound;
                        errors = new List<string> { ex.Message };
                        break;
                    default:
                        var message = new List<Message>();
                        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                        message.Add(new Message
                        {
                            Description = exception?.Message ?? "",
                            Type = MessageType.Error
                        });
                        var result = new Result<int>
                        {
                            Status = (HttpStatusCode)status,
                            Success = false,
                            Messages = message
                        };
                        await context.Response.WriteAsJsonAsync(result);
                        break;
                }

                //context.Response.StatusCode = status;
                //var message = new List<Message>();

                //message.Add(new Message
                //{
                //    Description = "User registration was successfull!",
                //    Type = MessageType.Error
                //});
                //var result = new Result<int>
                //{
                //    Status = (HttpStatusCode)status,
                //    Success = false,
                //    Messages = message
                //};
                //await context.Response.WriteAsJsonAsync(result);
            }
        });

        return app;
    }
}
