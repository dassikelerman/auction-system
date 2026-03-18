using AuctionSystem.Core.Entities;
using AuctionSystem.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Data;

public class AuctionRepository : IAuctionRepository
{
    private readonly AuctionDbContext _context;

    public AuctionRepository(AuctionDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Auction>> GetAllAsync()
    {
        return await _context.Auctions.Include(a => a.Bids).ToListAsync();
    }

    public async Task<Auction?> GetByIdAsync(int id)
    {
        return await _context.Auctions.Include(a => a.Bids)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    // זה המימוש שהיה חסר:
    public async Task UpdateAsync(Auction auction)
    {
        _context.Auctions.Update(auction);
        await _context.SaveChangesAsync();
    }
}