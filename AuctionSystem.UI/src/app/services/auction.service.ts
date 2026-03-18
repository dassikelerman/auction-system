import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import * as signalR from '@microsoft/signalr';
import { Auction, PlaceBid } from '../models/auction.model';

@Injectable({
  providedIn: 'root'
})
export class AuctionService {
  private apiUrl = 'http://localhost:5016/api/auctions'; 
  private hubConnection!: signalR.HubConnection;

  constructor(private http: HttpClient) { }

  getAuctions(): Observable<Auction[]> {
    return this.http.get<Auction[]>(this.apiUrl);
  }

  placeBid(bid: PlaceBid): Observable<any> {
    return this.http.post(`${this.apiUrl}/bid`, bid);
  }

  // שינינו ל-Promise כדי שהקומפוננטה תוכל לחכות לחיבור
  startConnection(): Promise<void> {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('http://localhost:5016/auctionhub', {
        skipNegotiation: true,
        transport: signalR.HttpTransportType.WebSockets
      })
      .withAutomaticReconnect()
      .build();

    return this.hubConnection.start();
  }

  addBidListener(callback: (auctionId: number, amount: number) => void) {
    if (this.hubConnection) {
      this.hubConnection.on('ReceiveBidUpdate', (auctionId: number, amount: number) => {
        console.log('SignalR message received!', auctionId, amount);
        callback(auctionId, amount);
      });
    }
  }
}