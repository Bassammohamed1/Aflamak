using DataAccessLayer.Models;

namespace DataAccessLayer.Repository.Interfaces
{
    public interface IPartsRepository : IRepository<Part>
    {
        Task<Part> GetPartWithAllDependencies(int id);
        IEnumerable<Part> GetAllPartsWithAllDependencies(int pageNumber, int pageSize);
        IQueryable<Part> GetFilteredPartsByTvShowIdWithAllDependencies(int id);
    }
}
