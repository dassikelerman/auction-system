using System.ComponentModel.DataAnnotations;

namespace AuctionSystem.Core.Entities;

public class Bid
{
    public int Id { get; set; }
    
    public int AuctionId { get; set; }
    
    public decimal Amount { get; set; }
    
    [Required]
    public string BidderName { get; set; } = string.Empty;
    
    public DateTime BidTime { get; set; }

    // קשר למכירה הפומבית
    public Auction? Auction { get; set; }
}