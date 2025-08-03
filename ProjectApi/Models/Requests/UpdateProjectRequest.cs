using Project.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace ProjectApi.Models.Requests;

public class UpdateProjectRequest : CreateProjectRequest
{
    [Required]
    [MaxLength(LengthConstants.IdMaxLength)]
    public string? Id { get; set; }
}
