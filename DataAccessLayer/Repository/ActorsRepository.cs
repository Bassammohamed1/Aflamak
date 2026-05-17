using DataAccessLayer.Data;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;

namespace DataAccessLayer.Repository
{
    public class ActorsRepository : Repository<Actor>, IActorsRepository
    {
        private readonly AppDbContext _context;

        public ActorsRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public (IQueryable<ActorFilms> actorFilms, IQueryable<ActorTvShows> actorTvShows) GetActorActorFilmsAndActorTvShows(int actorID)
        {
            var actorFilms = _context.ActorFilms
                .Where(af => af.ActorId == actorID);

            var actorTvShows = _context.ActorTvShows
               .Where(af => af.ActorId == actorID);

            return (actorFilms, actorTvShows);
        }
    }
}
