using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using System.Linq.Expressions;

namespace DataAccessLayer.Repository.Interfaces
{
    public interface IFilmsRepository : IRepository<Film>
    {
        Task<Film> GetFilmByPredicateWithAllDependencies(Expression<Func<Film, bool>> match);
        IEnumerable<Film> GetFilmsWithAllDependencies(int pageNumber, int pageSize, Expression<Func<Film, bool>>? match, Keys? orderKey, Keys? thenByOrderKey, bool? asc);
        Task<Film?> AddFilm(Film film, List<int> actorsIDs);
        Task<Film?> UpdateFilm(Film film, List<int> actorsIDs);
    }
}
