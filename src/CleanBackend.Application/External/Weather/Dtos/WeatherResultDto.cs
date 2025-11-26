namespace CleanBackend.Application.External.Weather.Dtos;

public class WeatherResultDto
{
    public double Temperature { get; set; }
    public double WindSpeed { get; set; }
    public string Time { get; set; } = string.Empty;
}