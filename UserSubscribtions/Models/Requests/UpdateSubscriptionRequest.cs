using System.ComponentModel.DataAnnotations;
using UserSubscribtions.Domain.Constants;

namespace UserSubscribtions.Models.Requests;

public class UpdateSubscriptionRequest
{
    public int Id { get; set; }

    [Required]
    [MaxLength(ModelConstants.SubscriptionTypeMaxLength)]
    public string Type { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }
}
