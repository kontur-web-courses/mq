namespace Models;

public sealed record ForecastGenerated(Guid MessageId, WeatherForecast[] Forecast)
{
    public const string QueueName = "weather-forecast";
}
