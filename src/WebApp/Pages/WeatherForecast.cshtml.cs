using Dotnet10.ApiClientProxy.Interfaces;
using Dotnet10.WebApp.Common.ResponseModels;
using DotNet10.WebApp.Common.DtoModels;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class WeatherForecastModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IHttpClientProxy _apiClientProxy;
    public List<WeatherForecast>? WeatherForecastList { get; set; }

    public WeatherForecastModel(IHttpClientProxy apiClientProxy, ILogger<IndexModel> logger, IConfiguration config)
    {
        _logger = logger;
        _apiClientProxy = apiClientProxy;
    }
    public async Task OnGet()
    {
        var response = await _apiClientProxy.GetApiWithQueryParams<Result<IEnumerable<WeatherForecast>>, object>(null, "weatherforecasts");

        WeatherForecastList = response?.Data?.ToList();

    }

}

