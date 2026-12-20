# Real-Time Auction System

A full-stack auction platform where bids appear live for every viewer. Built with **ASP.NET Core**, **SignalR**, **Entity Framework Core**, **SQL Server** and **Angular**.

## Features

- **Live bidding** – every accepted bid is pushed instantly to connected clients over SignalR (WebSockets).
- **Safe concurrent bids** – bid handling is serialized with a `SemaphoreSlim` lock, and the `Auction` entity carries a `RowVersion` concurrency token, so two simultaneous bids cannot corrupt the current price.
- **Automatic closing** – a background worker (`BackgroundService`) checks every minute for expired auctions, closes them and notifies clients.
- **Validation** – a bid is rejected if the auction is closed or the amount is not higher than the current price.

## Architecture

The backend follows a layered (Clean Architecture) structure:

| Layer | Responsibility |
|-------|----------------|
| `AuctionSystem.Core` | Entities (`Auction`, `Bid`), DTOs and interfaces – no external dependencies |
| `AuctionSystem.Data` | `DbContext`, repository implementation and EF Core migrations (code-first) |
| `AuctionSystem.Service` | Business logic, SignalR hub and the background worker |
| `AuctionSystem.Api` | Minimal API endpoints, dependency injection, CORS and Swagger |

The client (`AuctionSystem.UI`) is an Angular 17 app that lists the auctions and subscribes to live updates through `@microsoft/signalr`.

## API

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/auctions` | List all auctions |
| GET | `/api/auctions/{id}` | Get one auction |
| POST | `/api/auctions/bid` | Place a bid |
| WS | `/auctionhub` | SignalR hub for live updates |

## Running locally

**Backend**

1. Set `ConnectionStrings:DefaultConnection` in `AuctionSystem.Backend/AuctionSystem.Api/appsettings.json` to your SQL Server instance.
2. Apply the migrations and start the API:
   ```bash
   cd AuctionSystem.Backend
   dotnet ef database update --project AuctionSystem.Data --startup-project AuctionSystem.Api
   dotnet run --project AuctionSystem.Api
   ```

**Client**

```bash
cd AuctionSystem.UI
npm install
npm start
```

The client runs on `http://localhost:4200`.

## Tech stack

C# · ASP.NET Core (Minimal APIs) · SignalR · Entity Framework Core · SQL Server · Angular 17 · TypeScript
