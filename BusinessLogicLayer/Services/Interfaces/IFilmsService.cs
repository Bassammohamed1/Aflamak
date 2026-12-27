using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Helpers;
using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using System.Linq.Expressions;

namespace BusinessLogicLayer.Services.Interfaces
{
    public interface IFilmsService
    {
        Task<Film> GetFilmByID(int id);
        IEnumerable<Film> GetFilms(int pageNumber, int pageSize, Expression<Func<Film, bool>>? match, Keys? orderKey, bool? asc);
        Task<IEnumerable<Film>> GetFilteredFilms(int pageNumber, int pageSize, string? genre, string? country, int? language, int? type, int? year);
        Task<Result> AddFilm(FilmDTO film);
        Task<Result> UpdateFilm(FilmDTO film);
        Task<Result> DeleteFilm(Film film);
        Task<FilmDetailsDTO> FilmDetails(int filmID, string? userID);
        Task<FilmDetailsDTO> LikeFilm(int filmID, string userID);
        Task<FilmDetailsDTO> DisLikeFilm(int filmID, string userID);
        IQueryable<Film> GetFilmsForSearch(string key);
        Task<FilmDataForSelectListsDTO> GetFilmDataForSelectLists();
    }
}
