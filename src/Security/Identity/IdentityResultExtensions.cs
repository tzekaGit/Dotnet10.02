using Microsoft.AspNetCore.Identity;
using Dotnet10.Application.Common.Models;

namespace Dotnet10.Security.Identity;

public static class IdentityResultExtensions
{
    public static Result ToApplicationResult(this Result result)
    {
        return result.Succeeded
            ? Result.Success(result.Messages)
            : Result.Failure(result.Messages);
    }
}
