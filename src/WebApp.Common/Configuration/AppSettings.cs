using Dotnet10.WebApp.Common.Interfaces;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Dotnet10.WebApp.Common.Configuration;

/// <summary>
/// Represents the app settings
/// </summary>
public class AppSettings : IAppSettings
{
    #region Fields

    protected readonly Dictionary<Type, IConfig> _configurations;

    #endregion
    #region Properties

    /// <summary>
    /// Gets or sets raw configuration parameters
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JToken> Configuration { get; set; }
    public static string AppSettingsPath => "appsettings.json";
    public static string AppSettingsEnvironmentPath => "appsettings.{0}.json";
    #endregion

    #region Constroctor

    public AppSettings(IList<IConfig>? configurations = null)
    {
        _configurations = configurations
             ?.OrderBy(config => config.GetOrder())
             ?.ToDictionary(config => config.GetType(), config => config)
             ?? new Dictionary<Type, IConfig>();

        Configuration = new Dictionary<string, JToken>();
    }

    #endregion

    #region Methods

    /// <summary>
    /// Get configuration parameters by type
    /// </summary>
    /// <typeparam name="TConfig">Configuration type</typeparam>
    /// <returns>Configuration parameters</returns>
    public TConfig Get<TConfig>() where TConfig : class, IConfig
    {
        if (_configurations[typeof(TConfig)] is not TConfig config)
            throw new Exception($"No configuration with type '{typeof(TConfig)}' found");

        return config;
    }

    /// <summary>
    /// Update app settings
    /// </summary>
    /// <param name="configurations">Configurations to update</param>
    public void Update(IList<IConfig> configurations)
    {
        foreach (var config in configurations)
        {
            _configurations[config.GetType()] = config;
        }
    }

    #endregion


}
