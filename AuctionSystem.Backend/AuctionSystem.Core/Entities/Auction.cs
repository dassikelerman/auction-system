using System.ComponentModel.DataAnnotations;

namespace AuctionSystem.Core.Entities;

public class Auction
{
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    public decimal CurrentHighPrice { get; set; }
    
    public DateTime EndTime { get; set; }
    
    public bool IsClosed { get; set; }

    // הקולקציה של ההצעות
    public ICollection<Bid> Bids { get; set; } = new List<Bid>();

    // שדה ה-Concurrency למניעת התנגשויות
    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}