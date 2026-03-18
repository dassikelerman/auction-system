using AuctionSystem.Core.DTOs;
using AuctionSystem.Core.Entities;
using AuctionSystem.Core.Interfaces;
using AuctionSystem.Service.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Service;

public class AuctionService : IAuctionService
{
    private readonly IAuctionRepository _repository;
    private readonly IHubContext<AuctionHub> _hubContext;
    private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

    public AuctionService(IAuctionRepository repository, IHubContext<AuctionHub> hubContext)
    {
        _repository = repository;
        _hubContext = hubContext;
    }

    public async Task<IEnumerable<AuctionDto>> GetAllAuctionsAsync()
    {
        var auctions = await _repository.GetAllAsync();
        return auctions.Select(a => new AuctionDto 
        { 
            Id = a.Id, Title = a.Title, CurrentHighPrice = a.CurrentHighPrice, 
            IsClosed = a.IsClosed, EndTime = a.EndTime 
        });
    }

    public async Task<AuctionDto?> GetAuctionByIdAsync(int id)
    {
        var a = await _repository.GetByIdAsync(id);
        if (a == null) return null;
        return new AuctionDto 
        { 
            Id = a.Id, Title = a.Title, CurrentHighPrice = a.CurrentHighPrice, 
            IsClosed = a.IsClosed, EndTime = a.EndTime 
        };
    }

    public async Task<(bool Success, string Message)> PlaceBidAsync(PlaceBidDto bidDto)
    {
        await _semaphore.WaitAsync();
        try
        {
            var auction = await _repository.GetByIdAsync(bidDto.AuctionId);

            if (auction == null) return (false, "מכירה לא נמצאה");
            if (auction.IsClosed || auction.EndTime < DateTime.Now) return (false, "המכירה כבר סגורה");
            if (bidDto.Amount <= auction.CurrentHighPrice) return (false, "ההצעה חייבת להיות גבוהה מהמחיר הנוכחי");

            auction.CurrentHighPrice = bidDto.Amount;
            auction.Bids.Add(new Bid { Amount = bidDto.Amount, BidderName = bidDto.BidderName, BidTime = DateTime.Now });

            await _repository.UpdateAsync(auction);
            await _hubContext.Clients.Group($"Auction_{auction.Id}").SendAsync("ReceiveBidUpdate", auction.Id, auction.CurrentHighPrice);
            
            return (true, "ההצעה התקבלה בהצלחה!");
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task CloseExpiredAuctionsAsync()
    {
        var auctions = await _repository.GetAllAsync();
        var expired = auctions.Where(a => !a.IsClosed && a.EndTime < DateTime.Now).ToList();

        foreach (var a in expired)
        {
            a.IsClosed = true;
            await _repository.UpdateAsync(a);
            await _hubContext.Clients.All.SendAsync("AuctionClosed", a.Id);
        }
    }
}