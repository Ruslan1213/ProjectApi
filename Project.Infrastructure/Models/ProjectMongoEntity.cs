using Project.Domain.Models;

namespace Project.Infrastructure.Models;

[BsonCollection("projects")]
public class ProjectMongoEntity : BaseEntity<ProjectDto>
{
    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public List<Chart>? Charts { get; set; } = null!;

    public override void FromDomain(ProjectDto domain)
    {
        Id = domain.Id;
        UserId = domain.UserId;
        Name = domain.Name;
        Charts = domain.Charts?.Select(c => new Chart
        {
            Symbol = c.Symbol,
            Timeframe = c.Timeframe,
            Indicators = c.Indicators?.Select(i => new Indicator
            {
                Name = i.Name,
                Parameters = i.Parameters
            }).ToList()
        }).ToList();
    }

    public override ProjectDto MapToDomain()
    {
        return new ProjectDto
        {
            Id = Id,
            UserId = UserId,
            Name = Name,
            Charts = Charts?.Select(c => new ChartDto
            {
                Symbol = c.Symbol,
                Timeframe = c.Timeframe,
                Indicators = c.Indicators?.Select(i => new IndicatorDto
                {
                    Name = i.Name,
                    Parameters = i.Parameters
                }).ToList()
            }).ToList()
        };
    }
}
