using Dotnet10.Application.Common.Models;
using Dotnet10.Application.Queries.GetWithPagination;
using DotNet10.Application.Common.Models.BriefDto;
using DotNet10.Application.Common.Models.DtoModels;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Dotnet10.Api.Endpoints;

public class AppConfiguration : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet("configurations", GetConfigurationsWithPagination)
                    .ValidateRequest<GetConfigurationsWithPaginationQuery>();

        groupBuilder.MapGet("appConfigurations", GetAppConfigurationsWithPagination)
            .ValidateRequest<GetAppConfigurationsWithPaginationQuery>();

        //groupBuilder.MapPost(CreateConfiguration).RequireAuthorization();
        //groupBuilder.MapPut(UpdateConfiguration, "{id}").RequireAuthorization();

        //groupBuilder.MapDelete(DeleteConfiguration, "{id}").RequireAuthorization();
    }

    public async Task<Ok<PaginatedList<ConfigurationBriefDto>>> GetConfigurationsWithPagination(ISender sender, [AsParameters] GetConfigurationsWithPaginationQuery query)
    {
        var result = await sender.Send(query);
        return TypedResults.Ok(result);
    }


    public async Task<Ok<PaginatedList<AppConfigurationDto>>> GetAppConfigurationsWithPagination(ISender sender, [AsParameters] GetAppConfigurationsWithPaginationQuery query)
    {
        var result = await sender.Send(query);
        return TypedResults.Ok(result);
    }

    //public async Task<Created<int>> CreateConfiguration(ISender sender, CreateConfigurationCommand command)
    //{
    //    var id = await sender.Send(command);

    //    return TypedResults.Created($"/{nameof(Configurations)}/{id}", id);
    //}

    //public async Task<Results<NoContent, BadRequest>> UpdateConfiguration(ISender sender, int id, UpdateConfigurationCommand command)
    //{
    //    if (id != command.Id) return TypedResults.BadRequest();

    //    await sender.Send(command);

    //    return TypedResults.NoContent();
    //}

    //public async Task<Results<NoContent, BadRequest>> UpdateConfigurationDetail(ISender sender, int id, UpdateConfigurationDetailCommand command)
    //{
    //    if (id != command.Id) return TypedResults.BadRequest();

    //    await sender.Send(command);

    //    return TypedResults.NoContent();
    //}

    //public async Task<NoContent> DeleteConfiguration(ISender sender, int id)
    //{
    //    await sender.Send(new DeleteConfigurationCommand(id));

    //    return TypedResults.NoContent();
    //}
}
