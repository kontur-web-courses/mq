using System.Net.Http.Json;
using Consumer;
using MassTransit;
using MassTransit.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Producer;
using Xunit;

namespace Tests;

public class ForecastTests
{
    [Fact]
    public async Task GetWeatherForecast_SendsTheReturnedForecast()
    {
        await using var app = new ForecastApp();
        using var client = app.CreateClient();
        var harness = app.Services.GetRequiredService<ITestHarness>();

        var forecast = await client.GetFromJsonAsync<WeatherForecast[]>("/weatherforecast");

        Assert.NotNull(forecast);
        Assert.Equal(5, forecast.Length);
        Assert.True(await harness.Sent.Any<ForecastGenerated>());
        var sent = harness.Sent.Select<ForecastGenerated>().First().Context.Message;
        Assert.NotEqual(Guid.Empty, sent.MessageId);
        Assert.Equal(forecast, sent.Forecast);
    }

    [Fact]
    public async Task GetWeatherForecast_DeliversTheSentMessageToTheConsumer()
    {
        await using var app = new ForecastApp();
        using var client = app.CreateClient();
        var harness = app.Services.GetRequiredService<ITestHarness>();
        var consumer = harness.GetConsumerHarness<ForecastConsumer>();

        using var response = await client.GetAsync("/weatherforecast");
        response.EnsureSuccessStatusCode();

        Assert.True(await harness.Sent.Any<ForecastGenerated>());
        var sent = harness.Sent.Select<ForecastGenerated>().First().Context.Message;
        Assert.True(await consumer.Consumed.Any<ForecastGenerated>(x =>
            x.Exception == null && x.Context.Message.MessageId == sent.MessageId &&
            x.Context.Message.Forecast.SequenceEqual(sent.Forecast)));
    }

    private sealed class ForecastApp : WebApplicationFactory<ForecastPublisher>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
                services.AddMassTransitTestHarness(config =>
                {
                    config.AddConsumer<ForecastConsumer>()
                        .Endpoint(endpoint => endpoint.Name = ForecastGenerated.QueueName);
                }));
        }
    }
}
