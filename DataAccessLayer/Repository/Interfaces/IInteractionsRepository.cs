using DataAccessLayer.Models;

namespace DataAccessLayer.Repository.Interfaces
{
    public interface IInteractionsRepository : IRepository<Interaction>
    {
        Task<Interaction> GetUserInteractionsByItemID(string userID, int itemID);
    }
}
