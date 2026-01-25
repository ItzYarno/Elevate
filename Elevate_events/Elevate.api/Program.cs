using System.Text.Json.Serialization;
using Azure.Identity;
using Elevate.domain.Interface;
using Elevate.domain.Services;
using Elevate.Storage.Interface;
using Elevate.Storage.repository;
using Azure.Security.KeyVault.Secrets;
using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Serilog;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.OpenApi;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddOpenApi(); 

builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    })
    .AddMvcOptions(options =>
    {
        options.SuppressAsyncSuffixInActionNames = false;
    });

var secretClient = new SecretClient(new Uri("https://desend-keywault.vault.azure.net/"), new DefaultAzureCredential());
var connectionString = secretClient.GetSecret("EventRepositoryOptions--Connectionstring").Value.Value;
var containerName = secretClient.GetSecret("EventRepositoryOptions--ContainerName").Value.Value;
var databaseName = secretClient.GetSecret("EventRepositoryOptions--DatabaseName").Value.Value;

builder.Services.Configure<EventRepositoryOptions>(options =>
{
    options.Connectionstring = connectionString;
    options.ContainerName = containerName;
    options.DatabaseName = databaseName;
});

// Added Netlify origins to CORS configuration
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
    .AddJwtBearer(options =>
    {
        options.Authority = "https://elevate-auth3.azurewebsites.net";
        options.Authority = options.Authority ?? "https://localhost:5001";
        options.TokenValidationParameters.ValidateAudience = false;
        options.RequireHttpsMetadata = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.MapOpenApi();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapScalarApiReference(); 

app.Run();

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Starting up");

try
{
    builder.Configuration.AddAzureKeyVault(
        new Uri("https://desend-keywault.vault.azure.net/"),
        new DefaultAzureCredential());

    builder.Host.UseSerilog((ctx, lc) => lc
        .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}")
        .Enrich.FromLogContext()
        .ReadFrom.Configuration(ctx.Configuration));
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application start-up failed");
    throw;
}
