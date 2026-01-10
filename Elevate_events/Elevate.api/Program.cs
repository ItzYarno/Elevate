using System.Text.Json.Serialization;
using Elevate.domain.Interface;
using Elevate.domain.Services;
using Elevate.Storage.Interface;
using Elevate.Storage.repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IEventRepository, EventRepository>();

builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    })
    .AddMvcOptions(options =>
    {
        options.SuppressAsyncSuffixInActionNames = false;
    });

builder.Services.Configure<EventRepositoryOptions>(
    builder.Configuration.GetSection(
        nameof(EventRepositoryOptions)
    )
);



var app = builder.Build();
app.MapControllers();

app.Run();
