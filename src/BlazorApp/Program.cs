using BlazorApp.ClientProxy;
using BlazorApp.Components;

var builder = WebApplication.CreateBuilder(args);

//// Add service defaults & Aspire client integrations.
//builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddRazorComponents()
       .AddInteractiveServerComponents();

//builder.Services.AddOutputCache();

builder.Services.AddHttpClient<BlazorApiClient>(client =>
{
    // Try to get the Aspire-injected URL (Local Dev)
    // If not found, fall back to the site's own address (Production/Azure Proxy)
    var apiBaseAddress = builder.Configuration["ApiSettings:apiUri"]
                         ?? builder.Configuration["ApiBaseUrl"]
                         ?? "";


    client.BaseAddress = new Uri(apiBaseAddress);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

//app.UseOutputCache();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
