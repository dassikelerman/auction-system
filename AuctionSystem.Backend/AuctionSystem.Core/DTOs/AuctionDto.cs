namespace AuctionSystem.Core.DTOs;

public class AuctionDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal CurrentHighPrice { get; set; }
    public bool IsClosed { get; set; }
    public DateTime EndTime { get; set; }
}