using Elevate.Domain.Interfaces;
using Elevate.Domain.Services;
using Elevate.Persistentie.Entities;
using Elevate.Persistentie.Interfaces;
using Elevate.Persistentie.Repositorys;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("ElevateDb");
var serverVersion = ServerVersion.AutoDetect(connectionString);

builder.Services.AddDbContext<ElevateContext>(options => options.UseMySql(connectionString, serverVersion));

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IGradeService, GradeService>();
builder.Services.AddScoped<IClimbLocationService, ClimbLocationService>();
builder.Services.AddScoped<IRouteService, RouteService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IAttemptService, AttemptService>();

builder.Services.AddScoped<IClimbLocationRepository, ClimbLocationRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IGradeRepository, GradeRepository>();
builder.Services.AddScoped<IRouteRepository, RouteRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<IAttemptRepository, AttemptRepository>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowFrontend");

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<ElevateContext>();
	db.Database.Migrate();
}

builder.Services.AddAuthentication()
    .AddJwtBearer(options => 
    {
        options.Authority = "https://localhost:5001"; 
        options.TokenValidationParameters.ValidateAudience = false; 
    });

builder.Services.AddAuthorization();

app.Run();
