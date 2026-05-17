using DataAccessLayer.Data;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repository
{
    public class InteractionsRepository : Repository<Interaction>, IInteractionsRepository
    {
        private readonly AppDbContext _context;

        public InteractionsRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Interaction> GetUserInteractionsByItemID(string userID, int itemID)
        {
            return await _context.Interactions
                .FirstOrDefaultAsync(i => i.ItemId == itemID && i.UserId == userID);
        }
    }
}
