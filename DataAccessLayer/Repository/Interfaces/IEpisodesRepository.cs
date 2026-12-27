using DataAccessLayer.Models;

namespace DataAccessLayer.Repository.Interfaces
{
    public interface IEpisodesRepository : IRepository<Episode>
    {
        Task<Episode> GetEpisodeWithAllDependencies(int id);
        IEnumerable<Episode> GetAllEpisodesWithAllDependencies(int pageNumber, int pageSize);
        IQueryable<Episode> GetFilteredEpisodesByPartIdWithAllDependencies(int id);
    }
}
