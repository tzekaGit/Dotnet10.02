using DotNet10.WebApp.Common.DtoModels;

namespace DotNet10.WebApp.Common.Interfaces;

public interface IWeatherForecastService
{
    Task<List<WeatherForecast>> GetForecastsAsync();
}
