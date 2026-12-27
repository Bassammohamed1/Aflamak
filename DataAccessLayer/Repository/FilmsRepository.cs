using DataAccessLayer.Data;
using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DataAccessLayer.Repository
{
    public class FilmsRepository : Repository<Film>, IFilmsRepository
    {
        private readonly AppDbContext _context;

        public FilmsRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Film> GetFilmByPredicateWithAllDependencies(Expression<Func<Film, bool>> match)
        {
            return await _context.Films.AsSplitQuery().Include(x => x.Producer).Include(x => x.Category)
                .Include(x => x.Country).Include(y => y.ActorFilms).ThenInclude(z => z.Actor)
                .FirstOrDefaultAsync(match);
        }

        public IEnumerable<Film> GetFilmsWithAllDependencies(int pageNumber, int pageSize, Expression<Func<Film, bool>>? match, Keys? orderKey, Keys? thenByOrderKey, bool? asc)
        {
            var query = _context.Films.AsNoTracking().AsSplitQuery()
                .Include(m => m.Category).Include(m => m.Country).Include(m => m.Producer)
                .Include(x => x.ActorFilms).ThenInclude(m => m.Actor).AsQueryable();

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

        public async Task<Film?> AddFilm(Film film, List<int> actorsIDs)
        {
            await _context.Films.AddAsync(film);

            foreach (var i in actorsIDs)
            {
                var result = new ActorFilms()
                {
                    Film = film,
                    FilmId = film.Id,
                    ActorId = i
                };

                await _context.ActorFilms.AddAsync(result);
            }

            return film;
        }

        public async Task<Film?> UpdateFilm(Film film, List<int> actorsIDs)
        {
            _context.Films.Update(film);

            var existingActorFilms = await _context.ActorFilms.Where(af => af.FilmId == film.Id).ToListAsync();

            _context.ActorFilms.RemoveRange(existingActorFilms);

            foreach (var i in actorsIDs)
            {
                var result = new ActorFilms()
                {
                    FilmId = film.Id,
                    ActorId = i
                };

                await _context.ActorFilms.AddAsync(result);
            }

            return film;
        }
    }
}