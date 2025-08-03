namespace Project.Domain.Models;

public class AccountSettingDto : DomainDto
{
    public string Id { get; set; } = null!;

    public int UserId { get; set; }

    public string Language { get; set; } = null!;

    public string Theme { get; set; } = null!;
}
