using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Helpers;
using DataAccessLayer.Models;

namespace BusinessLogicLayer.Services.Interfaces
{
    public interface IEpisodesService
    {
        Task<Episode> GetEpisodeByID(int id);
        IEnumerable<Episode> GetAllEpisodes(int pageNumber, int pageSize);
        Task<Result> AddEpisode(Episode episode);
        Task<Result> UpdateEpisode(Episode episode);
        Task<Result> DeleteEpisode(Episode episode);
        Task<EpisodeDTO> GetRecentEpisodes(int? paramPageNumber, int? paramPageSize);
        Task<EpisodeDTO> LoadMoreEpisodes(int? page);
        Task<EpisodeDetailsDTO> EpisodeDetails(int id, string userID);
        Task<EpisodeDetailsDTO> LikeEpisode(int episodeID, string userID);
        Task<EpisodeDetailsDTO> DisLikeEpisode(int episodeID, string userID);
    }
}
