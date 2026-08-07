using Dotnet10.Application.Common.Models;
using Dotnet10.Application.Queries.Get;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Dotnet10.Api.Endpoints;

public class WeatherForecasts : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet(GetWeatherForecasts)
                    .RequireAuthorization();
    }

    public async Task<Ok<Result<IEnumerable<WeatherForecast>>>> GetWeatherForecasts(ISender sender)
    {
        var forecasts = await sender.Send(new GetWeatherForecastsQuery());

        return TypedResults.Ok(forecasts);
    }

}
