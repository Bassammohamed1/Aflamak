using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Helpers;
using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using System.Linq.Expressions;

namespace BusinessLogicLayer.Services.Interfaces
{
    public interface ITvShowsService
    {
        Task<TvShow> GetTvShowByID(int id);
        IEnumerable<TvShow> GetTvShows(int pageNumber, int pageSize, Expression<Func<TvShow, bool>>? match, Keys? orderKey, bool? asc);
        Task<IEnumerable<TvShow>> GetFilteredTvShows(int pageNumber, int pageSize, string genre, string country, int? language, int? year, bool isRamadan = false);
        Task<Result> AddTvShow(TvShowDTO tvShow);
        Task<Result> UpdateTvShow(TvShowDTO tvShow);
        Task<Result> DeleteTvShow(TvShow tvShow);
        Task<TvShowDetailsDTO> TvShowDetails(int tvShowID, string? userID);
        Task<TvShowDetailsDTO> LikeTvShow(int tvShowID, string userID);
        Task<TvShowDetailsDTO> DisLikeTvShow(int tvShowID, string userID);
        IQueryable<TvShow> GetTvShowsForSearch(string key);
        Task<TvShowDataForSelectListsDTO> GetTvShowDataForSelectLists();
        Task<IEnumerable<TvShow>> GetAllTvShowsForSelectList();
    }
}
