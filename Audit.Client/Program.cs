using Audit.Client;
using Audit.Client.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;


var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Messages temporaires (Snackbar) centrés en haut de l'écran
builder.Services.AddMudServices(config =>
    config.SnackbarConfiguration.PositionClass = MudBlazor.Defaults.Classes.Position.TopCenter);

builder.Services.AddHttpClient("Audit.ServerAPI",
        client => client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress))
    .AddHttpMessageHandler<BaseAddressAuthorizationMessageHandler>();
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("Audit.ServerAPI"));

builder.Services.AddMsalAuthentication(options =>
{
    builder.Configuration.Bind("Authentification", options.ProviderOptions.Authentication);
    options.ProviderOptions.DefaultAccessTokenScopes.Add("api://c96c268b-9055-4f3d-bd40-8eeb4ff101ec/access_as_user");
    options.ProviderOptions.LoginMode = "redirect";
});
builder.Services.AddCascadingAuthenticationState();

// Mode hors ligne : listes gardées sur le téléphone et file des audits non envoyés
builder.Services.AddScoped<HorsLigne>();
builder.Services.AddScoped<UtilisateurConnecte>();

await builder.Build().RunAsync();

