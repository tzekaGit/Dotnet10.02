using Dotnet10.Application.Commands.Create;
using Dotnet10.Application.Commands.Delete;
using Dotnet10.Application.Commands.Login;
using Dotnet10.Application.Commands.Update;
using Dotnet10.Application.Common.Models;
using Dotnet10.Application.Common.Models.BriefDto;
using Dotnet10.Application.Queries.GetTodoItemsWithPagination;
using Dotnet10.Domain.Constants;
using Dotnet10.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.RateLimiting;


namespace Dotnet10.Api.Endpoints;

public class Users : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet(GetUsersWithPagination)
                    .RequireAuthorization(Policies.ViewUsers)
                    .ValidateRequest<GetUsersWithPaginationQuery>();

        groupBuilder.MapGet(GetUserRolessWithPagination, "{id}/roles")
                    .RequireAuthorization(Policies.ViewUsers)
                    .ValidateRequest<GetUserRolesWithPaginationQuery>();


        groupBuilder.MapPost(CreateUser, "Create").RequireAuthorization(Policies.ManageUsers);
        groupBuilder.MapPut(UpdateUser, "Update/{id}").RequireAuthorization(Policies.ManageUsers);
        groupBuilder.MapPut(UpdateUserDetail, "UpdateDetail/{id}").RequireAuthorization(Policies.ManageUsers);
        groupBuilder.MapDelete(DeleteUser, "Delete/{id}").RequireAuthorization(Policies.ManageUsers);
        groupBuilder.MapPost(LoginUser, "Login").AllowAnonymous();
        groupBuilder.MapPost(RegisterUser, "Register").AllowAnonymous();
    }



    public async Task<Ok<PaginatedList<UserBriefDto>>> GetUsersWithPagination(ISender sender, [AsParameters] GetUsersWithPaginationQuery query)
    {
        var result = await sender.Send(query);
        return TypedResults.Ok(result);
    }

    public async Task<Ok<PaginatedList<UserRole>>> GetUserRolessWithPagination(ISender sender, [AsParameters] GetUserRolesWithPaginationQuery query)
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

    [Authorize(Policy = "DeleteUsers")]
    public async Task<NoContent> DeleteUser(ISender sender, Guid id)
    {
        await sender.Send(new DeleteUserCommand(id));
        return TypedResults.NoContent();
    }

    [EnableRateLimiting("LoginPolicy")]
    public async Task<IResult> LoginUser(ISender sender, LoginUserCommand command)
    {
        var result = await sender.Send(command);
        return TypedResults.Ok(result);
    }

    public async Task<IResult> RegisterUser(ISender sender, RegisterUserCommand command)
    {
        var result = await sender.Send(command);
        return TypedResults.Ok(result);
    }



}
