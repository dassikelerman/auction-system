using AuctionSystem.Data;
using AuctionSystem.Core.Interfaces;
using AuctionSystem.Core.DTOs;
using AuctionSystem.Service;
using AuctionSystem.Service.Hubs;
using AuctionSystem.Service.Workers;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);

// 1. הגדרת בסיס הנתונים
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AuctionDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. רישום השירותים (DI)
builder.Services.AddScoped<IAuctionRepository, AuctionRepository>();
builder.Services.AddScoped<IAuctionService, AuctionService>();

// 3. SignalR ותהליך רקע (Worker)
builder.Services.AddSignalR();
builder.Services.AddHostedService<AuctionSystem.Service.Workers.AuctionWorker>();

// 4. Swagger ו-CORS
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); 
    });
});

var app = builder.Build();

// הגדרת ה-Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("CorsPolicy");

// --- אובייקט נעילה למקביליות ---
var bidLock = new SemaphoreSlim(1, 1);

// --- מיפוי ה-Minimal API ---

// קבלת כל המכירות
app.MapGet("/api/auctions", async (IAuctionService auctionService) => 
{
    var auctions = await auctionService.GetAllAuctionsAsync();
    return Results.Ok(auctions);
});

// קבלת מכירה ספציפית לפי ID (חשוב לדרישות המורה!)
app.MapGet("/api/auctions/{id}", async (int id, IAuctionService auctionService) =>
{
    var auction = await auctionService.GetAuctionByIdAsync(id);
    return auction is not null ? Results.Ok(auction) : Results.NotFound("המכירה לא נמצאה");
});

// הגשת הצעת מחיר עם טיפול במקביליות (Concurrency)
app.MapPost("/api/auctions/bid", async (PlaceBidDto bid, AuctionDbContext db, IHubContext<AuctionHub> hubContext) => 
{
    await bidLock.WaitAsync(); // כניסה לנעילה
    try 
    {
        var auction = await db.Auctions.FindAsync(bid.AuctionId);
        
        if (auction == null) return Results.NotFound("המכירה לא קיימת");
        
        if (auction.IsClosed || auction.EndTime < DateTime.Now) 
            return Results.BadRequest("המכירה כבר נסגרה");

        if (bid.Amount <= auction.CurrentHighPrice)
            return Results.BadRequest("ההצעה חייבת להיות גבוהה מהמחיר הנוכחי");

        // עדכון הנתונים
        auction.CurrentHighPrice = bid.Amount;
        await db.SaveChangesAsync();

        // שליחת עדכון SignalR לכל המשתמשים
        await hubContext.Clients.All.SendAsync("ReceiveBidUpdate", auction.Id, auction.CurrentHighPrice);

        return Results.Ok(new { message = "ההצעה התקבלה בהצלחה!" });
    }
    finally 
    {
        bidLock.Release(); // שחרור הנעילה
    }
});

// מיפוי ה-SignalR Hub
app.MapHub<AuctionHub>("/auctionhub");

// --- קוד עזר: החייאת מכירות בכל הרצה לצורך בדיקה ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AuctionDbContext>();
    var auctions = db.Auctions.ToList();
    foreach (var auction in auctions)
    {
        auction.EndTime = DateTime.Now.AddDays(1);
        auction.IsClosed = false;
    }
    db.SaveChanges();
    Console.WriteLine("--- Auctions updated and opened for testing! ---");
}

app.Run();