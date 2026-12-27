using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;

namespace BusinessLogicLayer.Services
{
    public class EpisodesService : IEpisodesService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EpisodesService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Episode> GetEpisodeByID(int id)
        {
            return await _unitOfWork.Episodes.Get(id);
        }

        public IEnumerable<Episode> GetAllEpisodes(int pageNumber, int pageSize)
        {
            return _unitOfWork.Episodes.GetAllEpisodesWithAllDependencies(pageNumber, pageSize);
        }

        public async Task<Result> AddEpisode(Episode episode)
        {
            var addedEpisode = await _unitOfWork.Episodes.Add(episode);

            var result = await _unitOfWork.Commit();

            return addedEpisode is not null && result > 0 ? new Result() { Succeeded = true }
            : new Result() { Succeeded = false, Error = "An error ouccered while adding." };
        }

        public async Task<Result> UpdateEpisode(Episode episode)
        {
            var updatedEpisode = _unitOfWork.Episodes.Update(episode);

            var result = await _unitOfWork.Commit();

            return updatedEpisode is not null && result > 0 ? new Result() { Succeeded = true }
            : new Result() { Succeeded = false, Error = "An error ouccered while updating." };
        }

        public async Task<Result> DeleteEpisode(Episode episode)
        {
            var deletedEpisode = _unitOfWork.Episodes.Delete(episode);

            var result = await _unitOfWork.Commit();

            return deletedEpisode is not null && result > 0 ? new Result() { Succeeded = true }
            : new Result() { Succeeded = false, Error = "An error ouccered while deleting." };
        }

        public async Task<EpisodeDTO> GetRecentEpisodes(int? paramPageNumber, int? paramPageSize)
        {
            int pageSize = paramPageSize ?? 9;
            int pageNumber = paramPageNumber ?? 1;

            var allEpisodes = _unitOfWork.Episodes.GetAllEpisodesWithAllDependencies(pageNumber, pageSize).OrderByDescending(x => x.Date).ToList();

            int totalItems = allEpisodes.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var dto = new EpisodeDTO
            {
                Episodes = allEpisodes,
                CurrentPage = pageNumber,
                TotalPages = totalPages
            };

            return dto;
        }

        public async Task<EpisodeDTO> LoadMoreEpisodes(int? page)
        {
            int pageSize = 9;
            int pageNumber = page ?? 1;

            var episodes = (await this.GetRecentEpisodes(pageNumber, pageSize)).Episodes.ToList();

            var dto = new EpisodeDTO
            {
                Episodes = episodes
            };

            return dto;
        }

        public async Task<EpisodeDetailsDTO> EpisodeDetails(int id, string? userID)
        {
            var interaction = await _unitOfWork.Interactions.GetByPredicate(ui => ui.UserId == (userID ?? string.Empty) && ui.ItemId == id);

            var episode = await _unitOfWork.Episodes.GetEpisodeWithAllDependencies(id);

            if (episode is null)
                return new EpisodeDetailsDTO();

            var episodes = _unitOfWork.Episodes.GetFilteredEpisodesByPartIdWithAllDependencies(episode.PartId).ToList();

            var dto = new EpisodeDetailsDTO()
            {
                Episode = episode,
                Episodes = episodes,
                HasUserLiked = interaction is null ? false : interaction.IsLiked,
                HasUserDisliked = interaction is null ? false : interaction.IsDisLiked
            };

            return dto;
        }

        public async Task<EpisodeDetailsDTO> LikeEpisode(int episodeID, string userID)
        {
            Episode episode = new Episode();

            var interaction = await _unitOfWork.Interactions.GetByPredicate(ui => ui.UserId == userID && ui.ItemId == episodeID);

            if (interaction == null)
            {
                interaction = new Interaction
                {
                    UserId = userID,
                    ItemId = episodeID,
                    IsLiked = true,
                    IsDisLiked = false
                };

                await _unitOfWork.Interactions.Add(interaction);

                episode = await _unitOfWork.Episodes.GetEpisodeWithAllDependencies(episodeID);
                episode.NoOfLikes += 1;
            }
            else if (interaction.IsDisLiked)
            {
                interaction.IsLiked = true;
                interaction.IsDisLiked = false;

                episode = await _unitOfWork.Episodes.GetEpisodeWithAllDependencies(episodeID);
                episode.NoOfLikes += 1;
                episode.NoOfDisLikes -= 1;
            }
            else if (interaction.IsLiked)
            {
                interaction.IsLiked = false;

                episode = await _unitOfWork.Episodes.GetEpisodeWithAllDependencies(episodeID);
                episode.NoOfLikes -= 1;

                _unitOfWork.Interactions.Delete(interaction);
            }

            var result = await _unitOfWork.Commit();

            var episodes = _unitOfWork.Episodes.GetFilteredEpisodesByPartIdWithAllDependencies(episode.PartId).ToList();

            var data = new EpisodeDetailsDTO()
            {
                Episode = episode,
                Episodes = episodes,
                HasUserLiked = interaction.IsLiked,
                HasUserDisliked = interaction.IsDisLiked
            };

            return data;
        }

        public async Task<EpisodeDetailsDTO> DisLikeEpisode(int episodeID, string userID)
        {
            Episode episode = new Episode();

            var interaction = await _unitOfWork.Interactions.GetByPredicate(ui => ui.UserId == userID && ui.ItemId == episodeID);

            if (interaction == null)
            {
                interaction = new Interaction
                {
                    UserId = userID,
                    ItemId = episodeID,
                    IsLiked = false,
                    IsDisLiked = true
                };
                await _unitOfWork.Interactions.Add(interaction);

                episode = await _unitOfWork.Episodes.GetEpisodeWithAllDependencies(episodeID);
                episode.NoOfDisLikes += 1;
            }
            else if (interaction.IsLiked)
            {
                interaction.IsLiked = false;
                interaction.IsDisLiked = true;

                episode = await _unitOfWork.Episodes.GetEpisodeWithAllDependencies(episodeID);
                episode.NoOfDisLikes += 1;
                episode.NoOfLikes -= 1;
            }
            else if (interaction.IsDisLiked)
            {
                interaction.IsDisLiked = false;

                episode = await _unitOfWork.Episodes.GetEpisodeWithAllDependencies(episodeID);
                episode.NoOfDisLikes -= 1;

                _unitOfWork.Interactions.Delete(interaction);
            }

            var result = await _unitOfWork.Commit();

            var episodes = _unitOfWork.Episodes.GetFilteredEpisodesByPartIdWithAllDependencies(episode.PartId).ToList();

            var data = new EpisodeDetailsDTO()
            {
                Episode = episode,
                Episodes = episodes,
                HasUserLiked = interaction.IsLiked,
                HasUserDisliked = interaction.IsDisLiked
            };

            return data;
        }
    }
}
