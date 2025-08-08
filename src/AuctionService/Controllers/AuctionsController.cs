using AuctionService.Data;
using AuctionService.DTOs;
using AuctionService.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.Controllers;

[ApiController]
[Route("api/auctions")]
public class AuctionsController(AuctionDbContext db) : ControllerBase
{
    private readonly AuctionDbContext _db = db;

    [HttpGet]
    public async Task<ActionResult<List<AuctionDto>>> GetAllAuctions()
    {
        var auctions = await _db.Auctions
            .Include(x => x.Item)
            .OrderBy(x => x.Item.Make)
            .ToListAsync();
        return auctions.Select(x => x.ToAuctionDto())
            .ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AuctionDto>> GetAuctionById(Guid id)
    {
        var auction = await _db.Auctions
            .Include(x => x.Item)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (auction == null) return NotFound();

        return auction.ToAuctionDto();
    }

    [HttpPost]
    public async Task<ActionResult<AuctionDto>> CreateAuction(CreateAuctionDto dto)
    {
        var auction = dto.ToAuction();
        // TODO Add current user as seller
        auction.Seller = "test";
        _db.Auctions.Add(auction);
        var result = await _db.SaveChangesAsync() > 0;
        if (!result) return BadRequest("Could not save changes to the database.");

        return CreatedAtAction(nameof(GetAuctionById), new { id = auction.Id }, auction.ToAuctionDto());
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAuction(Guid id, UpdateAuctionDto dto)
    {
        var auction = await _db.Auctions
            .Include(x => x.Item)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (auction == null) return NotFound();

        // TODO check seller == username

        auction.Item.Make = dto.Make ?? auction.Item.Make;
        auction.Item.Model = dto.Model ?? auction.Item.Model;
        auction.Item.Color = dto.Color ?? auction.Item.Color;
        auction.Item.Mileage = dto.Mileage ?? auction.Item.Mileage;
        auction.Item.Year = dto.Year ?? auction.Item.Year;

        var result = await _db.SaveChangesAsync() > 0;
        if (!result) return BadRequest("Could not save changes to the database.");

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAuction(Guid id)
    {
        var auction = await _db.Auctions.FindAsync(id);
        if (auction == null) return NotFound();
        // TODO check seller == username

        _db.Auctions.Remove(auction);
        var result = await _db.SaveChangesAsync() > 0;
        if (!result) return BadRequest("Could not delete from the database.");

        return NoContent();
    }
}