namespace Project.Infrastructure.Models;

public class Chart
{
    public string Symbol { get; set; } = null!;

    public string Timeframe { get; set; } = null!;

    public List<Indicator>? Indicators { get; set; }
}
