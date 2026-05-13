using Azure.Identity;
using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Elevate.Domain.Interfaces;
using Elevate.Domain.Services;
using Elevate.Persistentie.Entities;
using Elevate.Persistentie.Interfaces;
using Elevate.Persistentie.Repositorys;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;
using System.Text.Json.Serialization;
using QuestPDF.Infrastructure;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddAzureKeyVault(
    new Uri("https://desend-keywault.vault.azure.net/"),
    new DefaultAzureCredential());

builder.Host.UseSerilog((ctx, lc) => lc
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}")
    .Enrich.FromLogContext()
    .ReadFrom.Configuration(ctx.Configuration));

builder.Services.AddOpenApi();

var connectionString = builder.Configuration["DesendCoreKey"];

builder.Services.AddDbContext<ElevateContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IGradeRepository, GradeRepository>();
builder.Services.AddScoped<IClimbStatsService, ClimbStatsService>();
builder.Services.AddScoped<IClimbLocationRepository, ClimbLocationRepository>();
builder.Services.AddScoped<IRouteRepository, RouteRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<IAttemptRepository, AttemptRepository>();
builder.Services.AddScoped<IUserLocationRepository, UserLocationRepository>();

builder.Services.AddScoped<IGradeService, GradeService>();
builder.Services.AddScoped<IClimbLocationService, ClimbLocationService>();
builder.Services.AddScoped<IRouteService, RouteService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IAttemptService, AttemptService>();
builder.Services.AddScoped<IUserLocationService, UserLocationService>();

builder.Services.AddHttpContextAccessor();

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

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.Authority = builder.Environment.IsDevelopment()
        ? "https://localhost:5001"
        : "https://elevate-auth3.azurewebsites.net";

    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
    options.TokenValidationParameters.ValidateAudience = false;
    options.MapInboundClaims = false;
    options.TokenValidationParameters.RoleClaimType = "role";
    options.TokenValidationParameters.NameClaimType = "sub";
});

builder.Services.AddHttpClient();
builder.Services.AddSingleton<IAuthorizationHandler, ElevateAuthHandler>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("UserReadPolicy", policy =>
        policy.Requirements.Add(
            new ClaimOrRoleRequirement(
                "elevate.api.read",
                "User"))
            );
    options.AddPolicy("AdminWritePolicy", policy =>
        policy.Requirements.Add(
            new ClaimOrRoleRequirement(
                "elevate.api.write",
                "Admin"))
            );
});

var app = builder.Build();

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
