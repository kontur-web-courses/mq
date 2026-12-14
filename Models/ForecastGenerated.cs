namespace Models;

public record ForecastGenerated(Guid MessageId, WeatherForecast[] Forecast)
{
    public const string QueueName = "weather-forecast";
}

public record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
