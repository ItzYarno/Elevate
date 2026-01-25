using Azure.Identity;
using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Elevate.Domain.Interfaces;
using Elevate.Domain.Services;
using Elevate.Persistentie.Entities;
using Elevate.Persistentie.Interfaces;
using Elevate.Persistentie.Repositorys;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;
using Serilog;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Starting up");

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddAzureKeyVault(
    new Uri("https://desend-keywault.vault.azure.net/"),
    new DefaultAzureCredential());

builder.Host.UseSerilog((ctx, lc) => lc
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}")
    .Enrich.FromLogContext()
    .ReadFrom.Configuration(ctx.Configuration));

builder.Services.AddOpenApi();

var connectionString = builder.Configuration["DesendCoreKey"];
builder.Services.AddDbContext<ElevateContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IGradeService, GradeService>();
builder.Services.AddScoped<IClimbLocationService, ClimbLocationService>();
builder.Services.AddScoped<IRouteService, RouteService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IAttemptService, AttemptService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "http://localhost:5174",
                "https://luminous-cat-92c597.netlify.app",
                "https://classy-griffin-6ad5ef.netlify.app")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddAuthentication()
    .AddJwtBearer("Prod", options =>
    {
        options.Authority = "https://elevate-auth3.azurewebsites.net";
        options.RequireHttpsMetadata = true;
        options.TokenValidationParameters.ValidateAudience = false;
    })
    .AddJwtBearer("Local", options =>
    {
        options.Authority = "https://localhost:5001";
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters.ValidateAudience = false;
    });

builder.Services.AddAuthorization(options =>
{
    options.DefaultPolicy = new AuthorizationPolicyBuilder()
        .AddAuthenticationSchemes("Prod", "Local")
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
