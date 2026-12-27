using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Helpers;
using DataAccessLayer.Models;

namespace BusinessLogicLayer.Services.Interfaces
{
    public interface IActorsService
    {
        Task<Actor> GetActorByID(int id);
        IEnumerable<Actor> GetAllActors(int pageNumber, int pageSize);
        Task<Result> AddActor(Actor actor);
        Task<Result> UpdateActor(Actor actor);
        Task<Result> DeleteActor(Actor actor);
        IQueryable<Actor> GetActorsForSearch(string key);
        Task<PersonDetailsDTO<Actor>> GetActorDetails(int id);
    }
}
