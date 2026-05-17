using DataAccessLayer.Models;

namespace DataAccessLayer.Repository.Interfaces
{
    public interface IActorsRepository : IRepository<Actor>
    {
        (IQueryable<ActorFilms> actorFilms, IQueryable<ActorTvShows> actorTvShows) GetActorActorFilmsAndActorTvShows(int actorID);
    }
}
