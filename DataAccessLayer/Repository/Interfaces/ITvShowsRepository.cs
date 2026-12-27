using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using System.Linq.Expressions;

namespace DataAccessLayer.Repository.Interfaces
{
    public interface ITvShowsRepository : IRepository<TvShow>
    {
        Task<TvShow> GetTvShowByPredicateWithAllDependencies(Expression<Func<TvShow, bool>> match);
        IEnumerable<TvShow> GetTvShowsWithAllDependencies(int pageNumber, int pageSize, Expression<Func<TvShow, bool>>? match, Keys? orderKey, Keys? thenByOrderKey, bool? asc);
        Task<TvShow?> AddTvShow(TvShow tvShow, List<int> actorsIDs);
        Task<TvShow?> UpdateTvShow(TvShow tvShow, List<int> actorsIDs);
    }
}
