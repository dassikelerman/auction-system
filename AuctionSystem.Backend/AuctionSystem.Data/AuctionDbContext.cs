using AuctionSystem.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Data;

public class AuctionDbContext : DbContext
{
    public AuctionDbContext(DbContextOptions<AuctionDbContext> options) : base(options) { }

    public DbSet<Auction> Auctions => Set<Auction>();
    public DbSet<Bid> Bids => Set<Bid>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Auction>().HasData(
        new Auction { 
            Id = 1, 
            Title = "Vintage Watch", 
            CurrentHighPrice = 100, // שונה מ-StartingPrice
            EndTime = DateTime.Now.AddMinutes(10), 
            IsClosed = false 
        },
        new Auction { 
            Id = 2, 
            Title = "Gaming Laptop", 
            CurrentHighPrice = 1500, // שונה מ-StartingPrice
            EndTime = DateTime.Now.AddHours(1), 
            IsClosed = false 
        }
    );
}
}