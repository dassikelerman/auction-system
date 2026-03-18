using AuctionSystem.Core.Entities;

namespace AuctionSystem.Core.Interfaces;

public interface IAuctionRepository
{
    Task<IEnumerable<Auction>> GetAllAsync();
    Task<Auction?> GetByIdAsync(int id);
    Task UpdateAsync(Auction auction); // השורה שחסרה לך
}