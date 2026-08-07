using Newtonsoft.Json.Linq;

namespace Dotnet10.WebApp.Common.Interfaces;

public interface IAppSettings
{
    static abstract string AppSettingsEnvironmentPath { get; }
    static abstract string AppSettingsPath { get; }
    Dictionary<string, JToken> Configuration { get; set; }

    TConfig Get<TConfig>() where TConfig : class, IConfig;
    void Update(IList<IConfig> configurations);
}
