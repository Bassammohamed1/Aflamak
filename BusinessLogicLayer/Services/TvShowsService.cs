using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BusinessLogicLayer.Services
{
    public class TvShowsService : ITvShowsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TvShowsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TvShow> GetTvShowByID(int id)
        {
            return await _unitOfWork.TvShows.GetTvShowByPredicateWithAllDependencies(f => f.Id == id);
        }

        public IEnumerable<TvShow> GetTvShows(int pageNumber, int pageSize, Expression<Func<TvShow, bool>>? match, Keys? orderKey, bool? asc)
        {
            return _unitOfWork.TvShows.GetTvShowsWithAllDependencies(pageNumber, pageSize, match, orderKey, orderKey == Keys.Year ? Keys.Month : Keys.Id, asc);
        }

        public async Task<IEnumerable<TvShow>> GetFilteredTvShows(int pageNumber, int pageSize, string genre, string country, int? language, int? year, bool isRamadan = false)
        {
            var query = await _unitOfWork.TvShows.GetAll();

            if (isRamadan)
            {
                query = query.Where(f => f.IsRamadan);
            }

            if (!string.IsNullOrEmpty(genre))
            {
                int genreId = int.Parse(genre);
                query = query.Where(f => f.CategoryId == genreId);
            }

            if (!string.IsNullOrEmpty(country))
            {
                int countryId = int.Parse(country);
                query = query.Where(f => f.CountryId == countryId);
            }

            if (language.HasValue && language.Value > 0)
            {
                query = query.Where(f => f.Language == language);
            }

            if (year.HasValue)
            {
                query = query.Where(f => f.Year == year);
            }

            return query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }

        public async Task<Result> AddTvShow(TvShowDTO data)
        {
            if (data.clientFile != null)
            {
                var stream = new MemoryStream();
                await data.clientFile.CopyToAsync(stream);
                data.dbImage = stream.ToArray();


                int languageId = (int)data.Language;
                int typeId = (int)data.Type;

                var tvShow = new TvShow()
                {
                    Id = data.Id,
                    Name = data.Name,
                    Description = data.Description,
                    dbImage = data.dbImage,
                    IsSeries = data.IsSeries,
                    IsRamadan = data.IsRamadan,
                    PartsNo = data.PartsNo,
                    NoOfLikes = data.NoOfLikes,
                    Year = data.Year,
                    Month = data.Month,
                    Type = typeId,
                    Language = languageId,
                    CountryId = data.CountryId,
                    CategoryId = data.CategoryId,
                    ProducerId = data.ProducerId
                };

                var addedTvShow = await _unitOfWork.TvShows.AddTvShow(tvShow, data.ActorsId);

                var result = await _unitOfWork.Commit();

                return addedTvShow is not null && result > 0 ? new Result() { Succeeded = true }
                : new Result() { Succeeded = false, Error = "An error ouccered while adding." };
            }

            return new Result() { Succeeded = false, Error = "clientFile is missing." };
        }

        public async Task<Result> UpdateTvShow(TvShowDTO data)
        {
            if (data.clientFile != null)
            {
                var stream = new MemoryStream();
                await data.clientFile.CopyToAsync(stream);
                data.dbImage = stream.ToArray();

                int languageId = (int)data.Language;
                int typeId = (int)data.Type;

                var tvShow = new TvShow()
                {
                    Id = data.Id,
                    Name = data.Name,
                    Description = data.Description,
                    dbImage = data.dbImage,
                    IsSeries = data.IsSeries,
                    IsRamadan = data.IsRamadan,
                    PartsNo = data.PartsNo,
                    NoOfLikes = data.NoOfLikes,
                    Year = data.Year,
                    Month = data.Month,
                    Type = typeId,
                    Language = languageId,
                    CountryId = data.CountryId,
                    CategoryId = data.CategoryId,
                    ProducerId = data.ProducerId,
                };

                var updatedTvShow = await _unitOfWork.TvShows.UpdateTvShow(tvShow, data.ActorsId);

                var result = await _unitOfWork.Commit();

                return updatedTvShow is not null && result > 0 ? new Result() { Succeeded = true }
                : new Result() { Succeeded = false, Error = "An error ouccered while updating." };
            }

            return new Result() { Succeeded = false, Error = "clientFile is missing." };
        }

        public async Task<Result> DeleteTvShow(TvShow tvShow)
        {
            var deletedTvShow = _unitOfWork.TvShows.Delete(tvShow);

            var result = await _unitOfWork.Commit();

            return deletedTvShow is not null && result > 0 ? new Result() { Succeeded = true }
            : new Result() { Succeeded = false, Error = "An error ouccered while deleting." };
        }

        public async Task<TvShowDetailsDTO> TvShowDetails(int tvShowID, string? userID)
        {
            var tvShow = await _unitOfWork.TvShows.GetTvShowByPredicateWithAllDependencies(f => f.Id == tvShowID);

            if (tvShow is null)
                throw new NullReferenceException();

            var tvShows = _unitOfWork.TvShows.GetTvShowsWithAllDependencies(1, 10, t => (t.Producer.Id == tvShow.ProducerId && t.Type == tvShow.Type)
            || (t.CategoryId == tvShow.CategoryId && t.Type == tvShow.Type && t.Language == tvShow.Language),
            null, null, null).ToList();

            var parts = _unitOfWork.Parts.GetFilteredPartsByTvShowIdWithAllDependencies(tvShow.Id).ToList();

            var interaction = await _unitOfWork.Interactions.GetByPredicate(i => i.UserId == (userID ?? string.Empty) && i.ItemId == tvShowID);

            var viewModel = new TvShowDetailsDTO()
            {
                TvShow = tvShow,
                TvShowParts = parts,
                RelatedTvShows = tvShows,
                HasUserLiked = interaction is not null ? interaction.IsLiked : false,
                HasUserDisliked = interaction is not null ? interaction.IsDisLiked : false,
            };

            return viewModel;
        }

        public async Task<TvShowDetailsDTO> LikeTvShow(int tvShowID, string userID)
        {
            TvShow tvShow = new TvShow();

            var interaction = await _unitOfWork.Interactions.GetByPredicate(ui => ui.UserId == userID && ui.ItemId == tvShowID);

            if (interaction == null)
            {
                interaction = new Interaction
                {
                    UserId = userID,
                    ItemId = tvShowID,
                    IsLiked = true,
                    IsDisLiked = false
                };

                await _unitOfWork.Interactions.Add(interaction);

                tvShow = await _unitOfWork.TvShows.GetTvShowByPredicateWithAllDependencies(f => f.Id == tvShowID);
                tvShow.NoOfLikes += 1;
            }
            else if (interaction.IsDisLiked)
            {
                interaction.IsLiked = true;
                interaction.IsDisLiked = false;

                tvShow = await _unitOfWork.TvShows.GetTvShowByPredicateWithAllDependencies(f => f.Id == tvShowID);

                tvShow.NoOfLikes += 1;
                tvShow.NoOfDisLikes -= 1;
            }
            else if (interaction.IsLiked)
            {
                interaction.IsLiked = false;

                tvShow = await _unitOfWork.TvShows.GetTvShowByPredicateWithAllDependencies(f => f.Id == tvShowID);

                tvShow.NoOfLikes -= 1;

                _unitOfWork.Interactions.Delete(interaction);
            }

            await _unitOfWork.Commit();

            var tvShows = _unitOfWork.TvShows.GetTvShowsWithAllDependencies(1, 10, t => t.Producer.Id == tvShow.ProducerId
            && (t.Type == tvShow.Type || t.CategoryId == tvShow.CategoryId)
            && (t.Type == tvShow.Type && t.Language == tvShow.Language),
            null, null, null).ToList();

            var parts = _unitOfWork.Parts.GetFilteredPartsByTvShowIdWithAllDependencies(tvShow.Id).ToList();

            var viewModel = new TvShowDetailsDTO()
            {
                TvShow = tvShow,
                RelatedTvShows = tvShows,
                TvShowParts = parts,
                HasUserLiked = interaction.IsLiked,
                HasUserDisliked = interaction.IsDisLiked
            };

            return viewModel;
        }

        public async Task<TvShowDetailsDTO> DisLikeTvShow(int tvShowID, string userID)
        {
            TvShow tvShow = new TvShow();

            var interaction = await _unitOfWork.Interactions.GetByPredicate(i => i.UserId == userID && i.ItemId == tvShowID);

            if (interaction == null)
            {
                interaction = new Interaction
                {
                    UserId = userID,
                    ItemId = tvShowID,
                    IsLiked = false,
                    IsDisLiked = true
                };
                await _unitOfWork.Interactions.Add(interaction);

                tvShow = await _unitOfWork.TvShows.GetTvShowByPredicateWithAllDependencies(f => f.Id == tvShowID);
                tvShow.NoOfDisLikes += 1;
            }
            else if (interaction.IsLiked)
            {
                interaction.IsLiked = false;
                interaction.IsDisLiked = true;

                tvShow = await _unitOfWork.TvShows.GetTvShowByPredicateWithAllDependencies(f => f.Id == tvShowID);

                tvShow.NoOfDisLikes += 1;
                tvShow.NoOfLikes -= 1;
            }
            else if (interaction.IsDisLiked)
            {
                interaction.IsDisLiked = false;

                tvShow = await _unitOfWork.TvShows.GetTvShowByPredicateWithAllDependencies(f => f.Id == tvShowID);

                tvShow.NoOfDisLikes -= 1;

                _unitOfWork.Interactions.Delete(interaction);
            }

            var result = await _unitOfWork.Commit();

            var tvShows = _unitOfWork.TvShows.GetTvShowsWithAllDependencies(1, 10, t => t.Producer.Id == tvShow.ProducerId
            && (t.Type == tvShow.Type || t.CategoryId == tvShow.CategoryId)
            && (t.Type == tvShow.Type && t.Language == tvShow.Language)
            , null, null, null).ToList();

            var parts = _unitOfWork.Parts.GetFilteredPartsByTvShowIdWithAllDependencies(tvShow.Id).ToList();

            var viewModel = new TvShowDetailsDTO()
            {
                TvShow = tvShow,
                RelatedTvShows = tvShows,
                TvShowParts = parts,
                HasUserLiked = interaction.IsLiked,
                HasUserDisliked = interaction.IsDisLiked
            };

            return viewModel;
        }

        public IQueryable<TvShow> GetTvShowsForSearch(string key)
        {
            var result = _unitOfWork.TvShows.GetAllByPredicate(a => a.Name.ToLower().Contains(key.ToLower()));

            return result.Any() ? result : Enumerable.Empty<TvShow>().AsQueryable();
        }

        public async Task<TvShowDataForSelectListsDTO> GetTvShowDataForSelectLists()
        {
            return new TvShowDataForSelectListsDTO()
            {
                Actors = await _unitOfWork.Actors.GetAll(),
                Producers = await _unitOfWork.Producers.GetAll(),
                Categories = await _unitOfWork.Categories.GetAll(),
                Countries = await _unitOfWork.Countries.GetAll()
            };
        }

        public async Task<IEnumerable<TvShow>> GetAllTvShowsForSelectList()
        {
            return (await _unitOfWork.TvShows.GetAll()).OrderBy(p => p.Name);
        }
    }
}