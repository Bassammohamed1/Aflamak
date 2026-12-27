using DataAccessLayer.Data;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repository
{
    public class EpisodesRepository : Repository<Episode>, IEpisodesRepository
    {
        private readonly AppDbContext _context;

        public EpisodesRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Episode> GetEpisodeWithAllDependencies(int id)
        {
            return await _context.Episodes.AsSplitQuery().Include(e => e.Part)
              .ThenInclude(p => p.TvShow).ThenInclude(t => t.Producer)
              .Include(e => e.Part).ThenInclude(p => p.TvShow)
              .ThenInclude(p => p.Category).Include(e => e.Part)
              .ThenInclude(p => p.TvShow).ThenInclude(p => p.Country)
              .Include(e => e.Part).ThenInclude(p => p.TvShow)
              .ThenInclude(p => p.ActorTvShows).ThenInclude(p => p.Actor).FirstOrDefaultAsync(e => e.Id == id);
        }

        public IEnumerable<Episode> GetAllEpisodesWithAllDependencies(int pageNumber, int pageSize)
        {
            return _context.Episodes.AsNoTracking().AsSplitQuery().Include(e => e.Part)
                .ThenInclude(p => p.TvShow).ThenInclude(t => t.Producer)
                .Include(e => e.Part).ThenInclude(p => p.TvShow)
                .ThenInclude(p => p.Category).Include(e => e.Part)
                .ThenInclude(p => p.TvShow).ThenInclude(p => p.Country)
                .Include(e => e.Part).ThenInclude(p => p.TvShow)
                .ThenInclude(p => p.ActorTvShows).ThenInclude(p => p.Actor)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }

        public IQueryable<Episode> GetFilteredEpisodesByPartIdWithAllDependencies(int id)
        {
            return _context.Episodes.AsNoTracking().AsSplitQuery().Where(e => e.PartId == id)
                .Include(e => e.Part).ThenInclude(p => p.TvShow).ThenInclude(t => t.Producer)
                .Include(e => e.Part).ThenInclude(p => p.TvShow).ThenInclude(p => p.Category)
                .Include(e => e.Part).ThenInclude(p => p.TvShow).ThenInclude(p => p.Country)
                .Include(e => e.Part).ThenInclude(p => p.TvShow).ThenInclude(p => p.ActorTvShows)
                .ThenInclude(p => p.Actor);
        }
    }
}