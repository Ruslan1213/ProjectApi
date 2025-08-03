using System.ComponentModel.DataAnnotations;
using UserSubscribtions.Domain.Constants;

namespace UserSubscribtions.Models.Requests;

public class UpdateUserRequest
{
    public int Id { get; set; }

    [Required]
    [MaxLength(ModelConstants.UserNameMaxLength)]
    public string Name { get; set; } = null!;

    [Required]
    [MaxLength(ModelConstants.UserEmailMaxLength)]
    public string Email { get; set; } = null!;

    public int? SubscriptionId { get; set; }
}
