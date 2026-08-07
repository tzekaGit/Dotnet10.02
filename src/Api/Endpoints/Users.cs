using Dotnet10.Application.Commands.Create;
using Dotnet10.Application.Commands.Delete;
using Dotnet10.Application.Commands.Login;
using Dotnet10.Application.Commands.Update;
using Dotnet10.Application.Common.Models;
using Dotnet10.Application.Common.Models.BriefDto;
using Dotnet10.Application.Queries.GetTodoItemsWithPagination;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using LoginRequest = Dotnet10.Application.Common.Models.RequestModels.LoginRequest;
using NewUserRequest = Dotnet10.Application.Common.Models.RequestModels.NewUserRequest;


namespace Dotnet10.Api.Endpoints;

public class Users : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet(GetUsersWithPagination)
                    .RequireAuthorization()
                    .ValidateRequest<GetUsersWithPaginationQuery>();

        groupBuilder.MapPost(CreateUser).RequireAuthorization();
        groupBuilder.MapPut(UpdateUser, "{id}").RequireAuthorization();
        groupBuilder.MapPut(UpdateUserDetail, "UpdateDetail/{id}").RequireAuthorization();
        groupBuilder.MapDelete(DeleteUser, "{id}").RequireAuthorization();
        groupBuilder.MapPost(LoginUser, "Login");
        groupBuilder.MapPost(RegisterUser, "Register");
    }



    public async Task<Ok<PaginatedList<UserBriefDto>>> GetUsersWithPagination(ISender sender, [AsParameters] GetUsersWithPaginationQuery query)
    {
        var result = await sender.Send(query);

        return TypedResults.Ok(result);
    }

    public async Task<Created<string>> CreateUser(ISender sender, CreateUserCommand command)
    {
        string id = await sender.Send(command);

        return TypedResults.Created($"/{nameof(Users)}/{id}", id);
    }

    public async Task<Results<NoContent, BadRequest>> UpdateUser(ISender sender, string id, UpdateUserCommand command)
    {
        if (id != command.Id) return TypedResults.BadRequest();

        await sender.Send(command);

        return TypedResults.NoContent();
    }

    public async Task<Results<NoContent, BadRequest>> UpdateUserDetail(ISender sender, string id, UpdateUserDetailCommand command)
    {
        if (id != command.Id) return TypedResults.BadRequest();

        await sender.Send(command);

        return TypedResults.NoContent();
    }

    public async Task<NoContent> DeleteUser(ISender sender, string id)
    {
        await sender.Send(new DeleteUserCommand(id));

        return TypedResults.NoContent();
    }

    [EnableRateLimiting("LoginPolicy")]
    public async Task<IResult> LoginUser(ISender sender, [FromBody] LoginRequest request)
    {
        var result = await sender.Send(new LoginUserCommand(request));
        return TypedResults.Ok(result);
    }

    public async Task<IResult> RegisterUser(ISender sender, [FromBody] NewUserRequest request)
    {
        var result = await sender.Send(new RegisterUserCommand(request));

        return TypedResults.Ok(result);
    }



}
