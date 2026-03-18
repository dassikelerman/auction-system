using Microsoft.AspNetCore.SignalR;

namespace AuctionSystem.Service.Hubs;

public class AuctionHub : Hub
{
    // המשתמש נרשם לעדכונים על מכירה ספציפית
    public async Task JoinAuction(int auctionId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"Auction_{auctionId}");
    }

    // המשתמש עוזב את המכירה
    public async Task LeaveAuction(int auctionId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Auction_{auctionId}");
    }
}