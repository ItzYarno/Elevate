using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Identity;
using Serilog;
using Elevate_IdentityServer;
using Duende.IdentityServer.Services;


Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Starting up");

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddScoped<IProfileService, ProfileService>();

    builder.Configuration.AddAzureKeyVault(
        new Uri("https://desend-keywault.vault.azure.net/"),
        new DefaultAzureCredential());

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowFrontend", policy =>
        {
            policy.WithOrigins("http://localhost:5173", "http://localhost:5174")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
    });

    builder.Host.UseSerilog((ctx, lc) => lc
        .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}")
        .Enrich.FromLogContext()
        .ReadFrom.Configuration(ctx.Configuration));

    var app = builder
        .ConfigureServices()
        .ConfigurePipeline();

    app.UseCors("AllowFrontend");

    if (args.Contains("/seed"))
    {
        Log.Information("Seeding database...");
        SeedData.EnsureSeedData(app);
        Log.Information("Done seeding database. Exiting.");
        return;
    }

    app.MapGet("/tesieman", (Microsoft.Extensions.Options.IOptions<IsOptions> options) =>
        $"Hello HOGENT! Ik geef het geheim prijs: '{options.Value.DesendIsKey}'");

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Unhandled exception");
}
finally
{
    Log.Information("Shut down complete");
    Log.CloseAndFlush();
}