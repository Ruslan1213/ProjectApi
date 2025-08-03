using Project.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace ProjectApi.Models.Requests;

public class UpdateAccountSettingRequest
{
    [Required]
    [MaxLength(LengthConstants.IdMaxLength)]
    public string Id { get; set; } = null!;

    public int UserId { get; set; }

    [Required]
    [MaxLength(LengthConstants.LanguageLength)]
    public string Language { get; set; } = null!;

    [Required]
    [MaxLength(LengthConstants.ThemeLength)]
    public string Theme { get; set; } = null!;
}

