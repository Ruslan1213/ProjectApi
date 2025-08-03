namespace UserSubscribtions.Domain.Models;

public class User : BaseEntity
{
    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int? SubscriptionId { get; set; }

    public Subscription? Subscription { get; set; }
}
