using AuctionSystem.Core.DTOs;

namespace AuctionSystem.Core.Interfaces;

public interface IAuctionService
{
    Task<IEnumerable<AuctionDto>> GetAllAuctionsAsync();
    Task<AuctionDto?> GetAuctionByIdAsync(int id);
    Task<(bool Success, string Message)> PlaceBidAsync(PlaceBidDto bidDto);
    Task CloseExpiredAuctionsAsync();
}