namespace UserSubscribtions.Domain.Models;

public class Subscription : BaseEntity
{
    public string Type { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public List<User>? Users { get; set; } = null!;
}
