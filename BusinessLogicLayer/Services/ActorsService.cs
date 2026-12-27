using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;

namespace BusinessLogicLayer.Services
{
    public class ActorsService : IActorsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ActorsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Actor> GetActorByID(int id)
        {
            return await _unitOfWork.Actors.Get(id);
        }

        public IEnumerable<Actor> GetAllActors(int pageNumber, int pageSize)
        {
            return _unitOfWork.Actors.GetAll(pageNumber, pageSize);
        }

        public async Task<Result> AddActor(Actor actor)
        {
            if (actor.clientFile != null)
            {
                var stream = new MemoryStream();
                await actor.clientFile.CopyToAsync(stream);
                actor.dbImage = stream.ToArray();

                var addedActor = await _unitOfWork.Actors.Add(actor);

                var result = await _unitOfWork.Commit();

                return addedActor is not null && result > 0 ? new Result() { Succeeded = true }
                : new Result() { Succeeded = false, Error = "An error ouccered while adding." };
            }

            return new Result() { Succeeded = false, Error = "clientFile is missing." };
        }

        public async Task<Result> UpdateActor(Actor actor)
        {
            if (actor.clientFile != null)
            {
                var stream = new MemoryStream();
                await actor.clientFile.CopyToAsync(stream);
                actor.dbImage = stream.ToArray();

                var updatedActor = _unitOfWork.Actors.Update(actor);

                var result = await _unitOfWork.Commit();

                return updatedActor is not null && result > 0 ? new Result() { Succeeded = true }
                : new Result { Succeeded = false, Error = "An error ouccered while updating." };
            }

            return new Result() { Succeeded = false, Error = "clientFile is missing." };
        }

        public async Task<Result> DeleteActor(Actor actor)
        {
            var deletedActor = _unitOfWork.Actors.Delete(actor);

            var result = await _unitOfWork.Commit();

            return deletedActor is not null && result > 0 ? new Result() { Succeeded = true }
            : new Result() { Succeeded = false, Error = "An error ouccered while deleting." };
        }

        public IQueryable<Actor> GetActorsForSearch(string key)
        {
            var result = _unitOfWork.Actors.GetAllByPredicate(a => a.Name.ToLower().Contains(key.ToLower())
            || a.AnotherLangName.ToLower().Contains(key.ToLower()));

            return result.Any() ? result : Enumerable.Empty<Actor>().AsQueryable();
        }

        public async Task<PersonDetailsDTO<Actor>> GetActorDetails(int id)
        {
            var actor = await _unitOfWork.Actors.Get(id);

            if (actor is not null)
            {
                var actorFilmsIDs = _unitOfWork.ActorFilms.GetAllByPredicate(af => af.ActorId == id)
                    .Select(a => a.FilmId);

                List<Film> actorFilms = new List<Film>();

                foreach (var filmID in actorFilmsIDs)
                    actorFilms.AddRange(_unitOfWork.Films.GetAllByPredicate(f => f.Id == filmID));

                var actorTvSsowsIDs = _unitOfWork.ActorTvShows.GetAllByPredicate(af => af.ActorId == id)
                    .Select(a => a.TvShowId);

                List<TvShow> actorTvShows = new List<TvShow>();

                foreach (var tvShowID in actorTvSsowsIDs)
                    actorTvShows.AddRange(_unitOfWork.TvShows.GetAllByPredicate(ts => ts.Id == tvShowID));

                var works = actorFilms.Select(f => new ItemDTO { Type = "Film", Item = f })
                    .Concat(actorTvShows.Select(t => new ItemDTO { Type = "TvShow", Item = t })).ToList();

                return new PersonDetailsDTO<Actor>()
                {
                    Person = actor,
                    Works = works
                };
            }

            throw new NullReferenceException();
        }
    }
}