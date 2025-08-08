namespace AuctionService.DTOs;

public record UpdateAuctionDto(
    string? Make,
    string? Model,
    string? Color,
    int? Year,
    int? Mileage
);