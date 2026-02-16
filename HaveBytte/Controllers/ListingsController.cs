using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HaveBytte.Data;
using HaveBytte.Models;
using HaveBytte.DTOs;
using System.Text.Json;

namespace HaveBytte.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ListingsController : ControllerBase
{
    private readonly AppDbContext _context;
    
    public ListingsController(AppDbContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ListingDto>>> GetNearby(
        [FromQuery] double lat = 55.6761,
        [FromQuery] double lng = 12.5683,
        [FromQuery] double radiusKm = 5)
    {
        var allListings = await _context.Listings
            .Include(l => l.User)
            .Where(l => l.Status == "available")
            .ToListAsync();
        
        var nearbyListings = allListings
            .Where(l => CalculateDistance(lat, lng, l.Latitude, l.Longitude) <= radiusKm)
            .Select(MapToDto)
            .ToList();
        
        return Ok(nearbyListings);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<ListingDto>> GetById(Guid id)
    {
        var listing = await _context.Listings
            .Include(l => l.User)
            .FirstOrDefaultAsync(l => l.Id == id);
        
        if (listing == null)
            return NotFound();
        
        listing.Views++;
        await _context.SaveChangesAsync();
        
        return Ok(MapToDto(listing));
    }
    
    [HttpPost]
    public async Task<ActionResult<ListingDto>> Create([FromBody] CreateListingDto dto)
    {
        var listing = new Listing
        {
            UserId = dto.UserId,
            Title = dto.Title,
            Description = dto.Description,
            Category = dto.Category,
            Quantity = dto.Quantity,
            PhotosJson = JsonSerializer.Serialize(dto.Photos ?? new List<string>()),
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            Address = dto.Address,
            ExactAddress = dto.ExactAddress,
            Type = dto.Type,
            TradeFor = dto.TradeFor,
            AvailableFrom = dto.AvailableFrom,
            AvailableUntil = dto.AvailableUntil,
            HarvestDate = dto.HarvestDate
        };
        
        _context.Listings.Add(listing);
        await _context.SaveChangesAsync();
        
        await _context.Entry(listing).Reference(l => l.User).LoadAsync();
        
        return CreatedAtAction(nameof(GetById), new { id = listing.Id }, MapToDto(listing));
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateListingDto dto)
    {
        var listing = await _context.Listings.FindAsync(id);
        if (listing == null) return NotFound();
        
        if (!string.IsNullOrEmpty(dto.Title)) listing.Title = dto.Title;
        if (dto.Description != null) listing.Description = dto.Description;
        if (!string.IsNullOrEmpty(dto.Quantity)) listing.Quantity = dto.Quantity;
        if (!string.IsNullOrEmpty(dto.Status)) listing.Status = dto.Status;
        
        listing.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        
        return NoContent();
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var listing = await _context.Listings.FindAsync(id);
        if (listing == null) return NotFound();
        
        _context.Listings.Remove(listing);
        await _context.SaveChangesAsync();
        
        return NoContent();
    }
    
    private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371;
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);
        
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        
        return R * c;
    }
    
    private double ToRadians(double degrees) => degrees * Math.PI / 180;
    
    private ListingDto MapToDto(Listing listing)
    {
        return new ListingDto
        {
            Id = listing.Id,
            UserId = listing.UserId,
            Title = listing.Title,
            Description = listing.Description,
            Category = listing.Category,
            Quantity = listing.Quantity,
            Photos = JsonSerializer.Deserialize<List<string>>(listing.PhotosJson) ?? new List<string>(),
            Latitude = listing.Latitude,
            Longitude = listing.Longitude,
            Address = listing.Address,
            Type = listing.Type,
            TradeFor = listing.TradeFor,
            Status = listing.Status,
            Views = listing.Views,
            CreatedAt = listing.CreatedAt,
            User = listing.User != null ? new UserDto
            {
                Id = listing.User.Id,
                DisplayName = listing.User.DisplayName,
                PhotoUrl = listing.User.PhotoUrl,
                Rating = listing.User.Rating
            } : null
        };
    }
}