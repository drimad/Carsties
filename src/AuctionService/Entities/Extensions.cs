using AuctionService.DTOs;

namespace AuctionService.Entities;

public static class Extensions
{
    public static AuctionDto ToAuctionDto(this Auction auction)
    {
        return new AuctionDto(
            auction.Id,
            auction.ReservePrice,
            auction.Seller,
            auction.Winner,
            auction.SoldAmount,
            auction.CurrentHighBid,
            auction.CreatedAt,
            auction.UpdatedAt,
            auction.AuctionEnd,
            auction.Status.ToString(),
            auction.Item.Make,
            auction.Item.Model,
            auction.Item.Year,
            auction.Item.Color,
            auction.Item.Mileage,
            auction.Item.ImageUrl
        );
    }

    public static AuctionDto ToAuctionDto(this Item item)
    {
        return new AuctionDto(
            item.Auction.Id,
            item.Auction.ReservePrice,
            item.Auction.Seller,
            item.Auction.Winner,
            item.Auction.SoldAmount,
            item.Auction.CurrentHighBid,
            item.Auction.CreatedAt,
            item.Auction.UpdatedAt,
            item.Auction.AuctionEnd,
            item.Auction.Status.ToString(),
            item.Make,
            item.Model,
            item.Year,
            item.Color,
            item.Mileage,
            item.ImageUrl
        );
    }

    public static Auction ToAuction(this CreateAuctionDto dto)
    {
        return new Auction
        {
            Id = Guid.NewGuid(),
            ReservePrice = dto.ReservePrice,
            Seller = "Anonymous",
            Winner = "Anonymous",
            SoldAmount = null,
            CurrentHighBid = null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            AuctionEnd = dto.AuctionEnd,
            Status = Status.Live,
            Item = new Item
            {
                Id = Guid.NewGuid(),
                Make = dto.Make,
                Model = dto.Model,
                Year = dto.Year,
                Color = dto.Color,
                Mileage = dto.Mileage,
                ImageUrl = dto.ImageUrl
            }
        };
    }

    public static Item ToItem(this CreateAuctionDto dto)
    {
        return new Item
        {
            Id = Guid.NewGuid(),
            Make = dto.Make,
            Model = dto.Model,
            Year = dto.Year,
            Color = dto.Color,
            Mileage = dto.Mileage,
            ImageUrl = dto.ImageUrl
        };
    }
}