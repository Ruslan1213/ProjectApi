using Project.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace ProjectApi.Models.Requests;

public class CreateChartsRequest
{
    [Required]
    [MaxLength(LengthConstants.SymbolLength)]
    public string? Symbol { get; set; }

    [Required]
    [MaxLength(LengthConstants.TimeframeLength)]
    public string? Timeframe { get; set; }

    public IEnumerable<CreateIndicatorRequest>? Indicators { get; set; }
}
