using Consumer;
using MassTransit;
using Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
var rabbitMq = builder.Configuration.GetRequiredSection("RabbitMq");
builder.Services.AddMassTransit(config =>
{
    config.AddConsumer<ForecastConsumer>();
    config.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitMq["Host"]!, rabbitMq["VirtualHost"]!, host =>
        {
            host.Username(rabbitMq["Username"]!);
            host.Password(rabbitMq["Password"]!);
        });

        cfg.ReceiveEndpoint(ForecastGenerated.QueueName, endpoint =>
        {
            endpoint.UseInMemoryOutbox(context);
            endpoint.ConfigureConsumer<ForecastConsumer>(context);
        });
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();
