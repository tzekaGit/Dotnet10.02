var builder = DistributedApplication.CreateBuilder(args);
var appEnv = Environment.GetEnvironmentVariable("API_ENV");

IResourceBuilder<IResourceWithConnectionString> dbConnectionString;

bool useContainers = false;
if (useContainers)
{
    var solutionRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
    dbConnectionString = builder.AddConnectionString($"GRAMOS2022Db-IMG")
                        ?? throw new Exception($"ASPR: Connection string 'GRAMOS2022Db-IMG' not found.");

    var apiContainer = builder.AddContainer("api", "api:dev")
        .WithDockerfile(solutionRoot, "src/Api/dockerFile.dev")
        .WithEnvironment("ASPNETCORE_URLS", "http://+:8080")
        .WithEnvironment("API_ENV", "IMG")
        .WithReference(dbConnectionString)
        .WithHttpEndpoint(targetPort: 8080, name: "http");

    // Resolve IdentityServer container dynamically
    //var identityUrl = apiContainer.GetEndpoint("http"); // AppHost knows container details
    //var baseUrl = identityUrl?.ToString()?.TrimEnd('/');
    //var tokenEndpoint = baseUrl + "/connect/token";

    builder.AddProject<Projects.WebApp>("blazorapp")
           .WithReference(apiContainer.GetEndpoint("http"));
    // .WithEnvironment("Auth__TokenEndpoint", $"{apiContainer.GetEndpoint("http")}/connect/token");

}
else
{
    dbConnectionString = builder.AddConnectionString($"GRAMOS2022Db-{appEnv}")
                       ?? throw new Exception($"ASPR: Connection string 'GRAMOS2022Db-IMG' not found.");
    // NATIVE MODE: Best for daily coding (No image build wait!)
    var apiservice = builder.AddProject<Projects.Api>("api")
                           .WithReference(dbConnectionString)
                           .WaitFor(dbConnectionString);

    builder.AddProject<Projects.BlazorApp>("blazorapp")
           .WithReference(apiservice.GetEndpoint("http"));
}


builder.Build().Run();
