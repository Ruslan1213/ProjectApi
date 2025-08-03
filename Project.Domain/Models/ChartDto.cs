namespace Project.Domain.Models;

public class ChartDto
{
    public string Symbol { get; set; } = null!;

    public string Timeframe { get; set; } = null!;

    public List<IndicatorDto>? Indicators { get; set; }
}
