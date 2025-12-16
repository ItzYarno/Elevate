
using Elevate.Domain.Interfaces;
using Elevate.Domain.Services;
using Elevate.Persistentie.Entities;
using Elevate.Persistentie.Interfaces;
using Elevate.Persistentie.Repositorys;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("ElevateDb");
var serverVersion = ServerVersion.AutoDetect(connectionString);

builder.Services.AddDbContext<ElevateContext>(options => options.UseMySql(connectionString, serverVersion));

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IGradeService, GradeService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IGradeRepository, GradeRepository>();

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<ElevateContext>();
	db.Database.Migrate();
}

app.Run();
