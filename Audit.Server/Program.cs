using Audit.Server.Data;
using Audit.Server.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<AuditEntreeSrv>();
builder.Services.AddScoped<CampagneSrv>();
builder.Services.AddScoped<EntreeSrv>();
builder.Services.AddScoped<MailSrv>();
builder.Services.AddScoped<RueSrv>();
builder.Services.AddScoped<PartieSrv>();
builder.Services.AddScoped<QuartierSrv>();
builder.Services.AddScoped<SousPartieSrv>();
builder.Services.AddScoped<UtilisateurSrv>();

builder.Services.AddControllers(options => options.Filters.Add<Audit.Server.RefuserAgentsFiltre>());
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AuditDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Audit")));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("Authentification"));
builder.Services.AddAuthorization();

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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers().RequireAuthorization();
app.MapFallbackToFile("index.html");

app.Run();
