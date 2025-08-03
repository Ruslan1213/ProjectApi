using Project.Domain.Models;
using Project.Infrastructure.Models;
using Project.Infrastructure.Models.Statistics;

namespace Project.Infrastructure.Interfaces
{
    public interface IProjectRepository : IRepository<ProjectMongoEntity, ProjectDto>
    {
        Task<IEnumerable<TopResult>> GetTopIndicatorsAsync(params int[] superUserIds);

        Task<IEnumerable<int>> GetIdsAsync();
    }
}
