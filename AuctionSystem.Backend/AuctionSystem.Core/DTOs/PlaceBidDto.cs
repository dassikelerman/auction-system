namespace AuctionSystem.Core.DTOs;

public record PlaceBidDto(
    int AuctionId,
    decimal Amount,
    string BidderName
);