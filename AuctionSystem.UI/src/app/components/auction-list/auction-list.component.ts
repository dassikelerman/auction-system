import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuctionService } from '../../services/auction.service';
import { Auction } from '../../models/auction.model';

@Component({
  selector: 'app-auction-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './auction-list.component.html',
  styleUrl: './auction-list.component.scss'
})
export class AuctionListComponent implements OnInit {
  auctions: Auction[] = [];
  bidderName: string = '';
  bidAmounts: { [key: number]: number } = {};

  constructor(private auctionService: AuctionService) {}

  ngOnInit(): void {
    // 1. טעינה ראשונית של הנתונים
    this.auctionService.getAuctions().subscribe(data => {
      this.auctions = data;
    });

    // 2. התחברות ל-SignalR ורק אז הפעלת המאזין
    this.auctionService.startConnection()
      .then(() => {
        console.log('*** SignalR Connected Successfully! ***');
        
        this.auctionService.addBidListener((auctionId, amount) => {
          const auction = this.auctions.find(a => a.id === auctionId);
          if (auction) {
            // עדכון המחיר ורענון המערך כדי שאנגולר יציג את השינוי מיד
            auction.currentHighPrice = amount;
            this.auctions = [...this.auctions]; 
          }
        });
      })
      .catch(err => console.error('SignalR Connection Error: ', err));
  }

  submitBid(auctionId: number) {
    const amount = this.bidAmounts[auctionId];
    
    if (!this.bidderName || !amount) {
      alert('נא להזין שם וסכום הצעה');
      return;
    }

    this.auctionService.placeBid({
      auctionId: auctionId,
      bidderName: this.bidderName,
      amount: amount
    }).subscribe({
      next: (response: any) => {
        alert(response.message || 'ההצעה התקבלה!');
        this.bidAmounts[auctionId] = 0; 
      },
      error: (err) => {
        alert(err.error?.message || err.error || 'שגיאה בשליחת ההצעה');
      }
    });
  }
}