using DataAccessLayer.Data;
using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DataAccessLayer.Repository
{
    public class TvShowsRepository : Repository<TvShow>, ITvShowsRepository
    {
        private readonly AppDbContext _context;

        public TvShowsRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<TvShow> GetTvShowByPredicateWithAllDependencies(Expression<Func<TvShow, bool>> match)
        {
            return await _context.TvShows.AsSplitQuery().Include(x => x.Producer).Include(x => x.Category)
                .Include(x => x.Country).Include(y => y.ActorTvShows).ThenInclude(z => z.Actor)
                .FirstOrDefaultAsync(match);
        }

        public IEnumerable<TvShow> GetTvShowsWithAllDependencies(int pageNumber, int pageSize, Expression<Func<TvShow, bool>>? match, Keys? orderKey, Keys? thenByOrderKey, bool? asc)
        {
            var query = _context.TvShows.AsNoTracking().AsSplitQuery()
                .Include(m => m.Category).Include(m => m.Country).Include(m => m.Producer)
                .Include(x => x.ActorTvShows).ThenInclude(m => m.Actor).AsQueryable();

            if (match is not null)
                query = query.Where(match);

            if (orderKey is not null && asc is not null)
            {
                if (thenByOrderKey is null)
                    query = asc == true ? query.OrderBy(f => EF.Property<object>(f, orderKey.ToString())) :
                        query.OrderByDescending(f => EF.Property<object>(f, orderKey.ToString()));

                else
                    query = asc == true ? query.OrderBy(f => EF.Property<object>(f, orderKey.ToString())).ThenBy(f => EF.Property<object>(f, thenByOrderKey.ToString())) :
                        query.OrderByDescending(f => EF.Property<object>(f, orderKey.ToString())).ThenByDescending(f => EF.Property<object>(f, thenByOrderKey.ToString()));
            }

            return query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }

        public async Task<TvShow?> AddTvShow(TvShow tvShow, List<int> actorsIDs)
        {
            await _context.TvShows.AddAsync(tvShow);

            foreach (var i in actorsIDs)
            {
                var result = new ActorTvShows()
                {
                    TvShow = tvShow,
                    TvShowId = tvShow.Id,
                    ActorId = i
                };

                await _context.ActorTvShows.AddAsync(result);
            }

            return tvShow;
        }

        public async Task<TvShow?> UpdateTvShow(TvShow tvShow, List<int> actorsIDs)
        {
            _context.TvShows.Update(tvShow);

            var existingActorTvShows = await _context.ActorTvShows.Where(af => af.TvShowId == tvShow.Id).ToListAsync();

            _context.ActorTvShows.RemoveRange(existingActorTvShows);

            foreach (var i in actorsIDs)
            {
                var result = new ActorTvShows()
                {
                    TvShowId = tvShow.Id,
                    ActorId = i
                };

                await _context.ActorTvShows.AddAsync(result);
            }

            return tvShow;
        }
    }
}