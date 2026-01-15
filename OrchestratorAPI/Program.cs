using Common;
using MassTransit;
using OrchestratorAPI;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IServiceBus, RabbitMQBus>();

builder.Services.AddMassTransit(config =>
{
    // Consumer discovery
    config.AddConsumers(Assembly.GetExecutingAssembly());

    // RabbitMQ configuration
    config.UsingRabbitMq((context, cfg) =>
    {
        var configuration = context.GetRequiredService<IConfiguration>();
        var connectionString = configuration.GetConnectionString("rabbitmq");

        cfg.Host(connectionString);
        cfg.ConfigureEndpoints(context);
    });
});

builder.Services.AddScoped<ProductManagementOrchestrator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
