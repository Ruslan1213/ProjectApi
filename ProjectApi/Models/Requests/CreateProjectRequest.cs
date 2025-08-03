using Project.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace ProjectApi.Models.Requests;

public class CreateProjectRequest
{
    public int UserId { get; set; }

    [Required]
    [MaxLength(LengthConstants.ProjectNameLength)]
    public string? Name { get; set; }

    public IEnumerable<CreateChartsRequest>? Charts { get; set; }
}
