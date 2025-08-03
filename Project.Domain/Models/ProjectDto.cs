namespace Project.Domain.Models;

public class ProjectDto : DomainDto
{
    public string Id { get; set; } = null!;

    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public List<ChartDto>? Charts { get; set; } = null!;
}
