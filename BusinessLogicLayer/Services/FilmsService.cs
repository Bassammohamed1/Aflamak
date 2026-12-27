using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;
using System.Linq.Expressions;

namespace BusinessLogicLayer.Services
{
    public class FilmsService : IFilmsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FilmsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Film> GetFilmByID(int id)
        {
            return await _unitOfWork.Films.GetFilmByPredicateWithAllDependencies(f => f.Id == id);
        }

        public IEnumerable<Film> GetFilms(int pageNumber, int pageSize, Expression<Func<Film, bool>>? match, Keys? orderKey, bool? asc)
        {
            return _unitOfWork.Films.GetFilmsWithAllDependencies(pageNumber, pageSize, match, orderKey, orderKey == Keys.Year ? Keys.Month : Keys.Id, asc);
        }

        public async Task<IEnumerable<Film>> GetFilteredFilms(int pageNumber, int pageSize, string? genre, string? country, int? language, int? type, int? year)
        {
            var query = await _unitOfWork.Films.GetAll();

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

            if (type.HasValue && type.Value > 0)
            {
                query = query.Where(f => f.Type == type);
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

        public async Task<Result> AddFilm(FilmDTO data)
        {
            if (data.clientFile != null)
            {
                var stream = new MemoryStream();
                await data.clientFile.CopyToAsync(stream);
                data.dbImage = stream.ToArray();


                int languageId = (int)data.Language;
                int typeId = (int)data.Type;

                var film = new Film()
                {
                    Id = data.Id,
                    Name = data.Name,
                    Description = data.Description,
                    dbImage = data.dbImage,
                    IsSeries = data.IsSeries,
                    PartsNo = data.PartsNo,
                    Root = data.Root,
                    NoOfLikes = data.NoOfLikes,
                    NoOfDisLikes = data.NoOfDisLikes,
                    Year = data.Year,
                    Month = data.Month,
                    Type = typeId,
                    Language = languageId,
                    CountryId = data.CountryId,
                    CategoryId = data.CategoryId,
                    ProducerId = data.ProducerId
                };

                var addedFilm = await _unitOfWork.Films.AddFilm(film, data.ActorsId);

                var result = await _unitOfWork.Commit();

                return addedFilm is not null && result > 0 ? new Result() { Succeeded = true }
                : new Result() { Succeeded = false, Error = "An error ouccered while adding." };
            }

            return new Result() { Succeeded = false, Error = "clientFile is missing." };
        }

        public async Task<Result> UpdateFilm(FilmDTO data)
        {
            if (data.clientFile != null)
            {
                var stream = new MemoryStream();
                await data.clientFile.CopyToAsync(stream);
                data.dbImage = stream.ToArray();

                int languageId = (int)data.Language;
                int typeId = (int)data.Type;

                var film = new Film()
                {
                    Id = data.Id,
                    Name = data.Name,
                    Description = data.Description,
                    dbImage = data.dbImage,
                    IsSeries = data.IsSeries,
                    PartsNo = data.PartsNo,
                    Root = data.Root,
                    NoOfLikes = data.NoOfLikes,
                    NoOfDisLikes = data.NoOfDisLikes,
                    Year = data.Year,
                    Month = data.Month,
                    Type = typeId,
                    Language = languageId,
                    CountryId = data.CountryId,
                    CategoryId = data.CategoryId,
                    ProducerId = data.ProducerId
                };

                var updatedFilm = await _unitOfWork.Films.UpdateFilm(film, data.ActorsId);

                var result = await _unitOfWork.Commit();

                return updatedFilm is not null && result > 0 ? new Result() { Succeeded = true }
                : new Result() { Succeeded = false, Error = "An error ouccered while updating." };
            }

            return new Result() { Succeeded = false, Error = "clientFile is missing." };
        }

        public async Task<Result> DeleteFilm(Film film)
        {
            var deletedFilm = _unitOfWork.Films.Delete(film);

            var result = await _unitOfWork.Commit();

            return deletedFilm is not null && result > 0 ? new Result() { Succeeded = true }
            : new Result() { Succeeded = false, Error = "An error ouccered while deleting." };
        }

        public async Task<FilmDetailsDTO> FilmDetails(int filmID, string? userID)
        {
            var film = await _unitOfWork.Films.GetFilmByPredicateWithAllDependencies(f => f.Id == filmID);

            if (film is null)
                throw new NullReferenceException();

            var films = _unitOfWork.Films.GetFilmsWithAllDependencies(1, 10, f => (f.Root != null && f.Root == film.Root)
            || (f.Producer.Id == film.ProducerId && f.Type == film.Type)
            || (f.CategoryId == film.CategoryId && f.Type == film.Type),
            null, null, null).ToList();

            var interaction = await _unitOfWork.Interactions.GetByPredicate(i => i.UserId == (userID ?? string.Empty) && i.ItemId == filmID);

            var viewModel = new FilmDetailsDTO()
            {
                Film = film,
                RelatedFilms = films,
                HasUserLiked = interaction is not null ? interaction.IsLiked : false,
                HasUserDisliked = interaction is not null ? interaction.IsDisLiked : false,
            };

            return viewModel;
        }

        public async Task<FilmDetailsDTO> LikeFilm(int filmID, string userID)
        {
            Film film = new Film();

            var interaction = await _unitOfWork.Interactions.GetByPredicate(ui => ui.UserId == userID && ui.ItemId == filmID);

            if (interaction == null)
            {
                interaction = new Interaction
                {
                    UserId = userID,
                    ItemId = filmID,
                    IsLiked = true,
                    IsDisLiked = false
                };

                await _unitOfWork.Interactions.Add(interaction);

                film = await _unitOfWork.Films.GetFilmByPredicateWithAllDependencies(f => f.Id == filmID);
                film.NoOfLikes += 1;
            }
            else if (interaction.IsDisLiked)
            {
                interaction.IsLiked = true;
                interaction.IsDisLiked = false;

                film = await _unitOfWork.Films.GetFilmByPredicateWithAllDependencies(f => f.Id == filmID);

                film.NoOfLikes += 1;
                film.NoOfDisLikes -= 1;
            }
            else if (interaction.IsLiked)
            {
                interaction.IsLiked = false;

                film = await _unitOfWork.Films.GetFilmByPredicateWithAllDependencies(f => f.Id == filmID);

                film.NoOfLikes -= 1;

                _unitOfWork.Interactions.Delete(interaction);
            }

            await _unitOfWork.Commit();

            var films = _unitOfWork.Films.GetFilmsWithAllDependencies(1, 10, f => f.Root != null && (f.Root == film.Root || f.Producer.Id == film.ProducerId)
            && (f.Type == film.Type || f.CategoryId == film.CategoryId)
            && f.Type == film.Type, null, null, null).ToList();

            var viewModel = new FilmDetailsDTO()
            {
                Film = film,
                RelatedFilms = films,
                HasUserLiked = interaction.IsLiked,
                HasUserDisliked = interaction.IsDisLiked
            };

            return viewModel;
        }

        public async Task<FilmDetailsDTO> DisLikeFilm(int filmID, string userID)
        {
            Film film = new Film();

            var interaction = await _unitOfWork.Interactions.GetByPredicate(i => i.UserId == userID && i.ItemId == filmID);

            if (interaction == null)
            {
                interaction = new Interaction
                {
                    UserId = userID,
                    ItemId = filmID,
                    IsLiked = false,
                    IsDisLiked = true
                };
                await _unitOfWork.Interactions.Add(interaction);

                film = await _unitOfWork.Films.GetFilmByPredicateWithAllDependencies(f => f.Id == filmID);
                film.NoOfDisLikes += 1;
            }
            else if (interaction.IsLiked)
            {
                interaction.IsLiked = false;
                interaction.IsDisLiked = true;

                film = await _unitOfWork.Films.GetFilmByPredicateWithAllDependencies(f => f.Id == filmID);

                film.NoOfDisLikes += 1;
                film.NoOfLikes -= 1;
            }
            else if (interaction.IsDisLiked)
            {
                interaction.IsDisLiked = false;

                film = await _unitOfWork.Films.GetFilmByPredicateWithAllDependencies(f => f.Id == filmID);

                film.NoOfDisLikes -= 1;

                _unitOfWork.Interactions.Delete(interaction);
            }

            var result = await _unitOfWork.Commit();

            var films = _unitOfWork.Films.GetFilmsWithAllDependencies(1, 10, f => f.Root != null
            && (f.Root == film.Root || f.Producer.Id == film.ProducerId)
            && (f.Type == film.Type || f.CategoryId == film.CategoryId)
            && f.Type == film.Type, null, null, null).ToList();

            var viewModel = new FilmDetailsDTO()
            {
                Film = film,
                RelatedFilms = films,
                HasUserLiked = interaction.IsLiked,
                HasUserDisliked = interaction.IsDisLiked
            };

            return viewModel;
        }

        public IQueryable<Film> GetFilmsForSearch(string key)
        {
            var result = _unitOfWork.Films.GetAllByPredicate(a => a.Name.ToLower().Contains(key.ToLower()));

            return result.Any() ? result : Enumerable.Empty<Film>().AsQueryable();
        }

        public async Task<FilmDataForSelectListsDTO> GetFilmDataForSelectLists()
        {
            return new FilmDataForSelectListsDTO()
            {
                Actors = await _unitOfWork.Actors.GetAll(),
                Producers = await _unitOfWork.Producers.GetAll(),
                Categories = await _unitOfWork.Categories.GetAll(),
                Countries = await _unitOfWork.Countries.GetAll()
            };
        }
    }
}