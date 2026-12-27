using DataAccessLayer.Data;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repository
{
    public class PartsRepository : Repository<Part>, IPartsRepository
    {
        private readonly AppDbContext _context;

        public PartsRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Part> GetPartWithAllDependencies(int id)
        {
            return await _context.Parts.AsSplitQuery().Include(p => p.TvShow).ThenInclude(p => p.Producer)
                .Include(p => p.TvShow).ThenInclude(p => p.Category)
                .Include(p => p.TvShow).ThenInclude(p => p.Country)
                .Include(p => p.TvShow).ThenInclude(p => p.ActorTvShows).ThenInclude(p => p.Actor)
                .AsSplitQuery().FirstOrDefaultAsync(p => p.Id == id);
        }

        public IEnumerable<Part> GetAllPartsWithAllDependencies(int pageNumber, int pageSize)
        {
            return _context.Parts.AsNoTracking().AsSplitQuery()
                .Include(p => p.TvShow).ThenInclude(p => p.Producer).Include(p => p.TvShow)
                .ThenInclude(p => p.Category).Include(p => p.TvShow).ThenInclude(p => p.Country)
                .Include(p => p.TvShow).ThenInclude(p => p.ActorTvShows).ThenInclude(p => p.Actor)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }

        public IQueryable<Part> GetFilteredPartsByTvShowIdWithAllDependencies(int id)
        {
            return _context.Parts.AsNoTracking().AsSplitQuery().Where(p => p.TvShowId == id)
                .Include(p => p.TvShow).ThenInclude(p => p.Producer)
                .Include(p => p.TvShow).ThenInclude(p => p.Category)
                .Include(p => p.TvShow).ThenInclude(p => p.Country)
                .Include(p => p.TvShow).ThenInclude(p => p.ActorTvShows).ThenInclude(p => p.Actor);
        }
    }
}