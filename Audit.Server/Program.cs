using Audit.Server.Data;
using Audit.Server.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<AuditEntreeSrv>();
builder.Services.AddScoped<CampagneSrv>();
builder.Services.AddScoped<EntreeSrv>();
builder.Services.AddScoped<RueSrv>();
builder.Services.AddScoped<PartieSrv>();
builder.Services.AddScoped<QuartierSrv>();
builder.Services.AddScoped<SousPartieSrv>();
builder.Services.AddScoped<UtilisateurSrv>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AuditDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Audit")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var campagneSrv = scope.ServiceProvider.GetRequiredService<CampagneSrv>();
    await campagneSrv.creerCampagne(DateTime.Now.Year);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseWebAssemblyDebugging();
}

app.UseHttpsRedirection();

app.MapStaticAssets();

app.UseAuthorization();

app.MapControllers();
app.MapFallbackToFile("index.html");  // toute URL inconnue renvoie vers l'app Blazor

app.Run();
