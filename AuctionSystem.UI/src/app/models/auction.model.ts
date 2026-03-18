export interface Auction {
    id: number;
    title: string;
    currentHighPrice: number;
    endTime: Date;
    isClosed: boolean;
}

export interface PlaceBid {
    auctionId: number;
    bidderName: string;
    amount: number;
}