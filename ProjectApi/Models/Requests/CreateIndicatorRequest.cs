using Project.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace ProjectApi.Models.Requests;

public class CreateIndicatorRequest
{
    [Required]
    [MaxLength(LengthConstants.IndicatorNameLength)]
    public string? Name { get; set; }

    [Required]
    [MaxLength(LengthConstants.IndicatorParametersLength)]
    public string? Parameters { get; set; }
}
