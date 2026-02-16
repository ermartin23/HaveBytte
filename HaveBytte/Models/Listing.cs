using System.ComponentModel.DataAnnotations;

namespace HaveBytte.Models;

public class Listing
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    [Required]
    public string Category { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string Quantity { get; set; } = string.Empty;
    
    public string PhotosJson { get; set; } = "[]";
    
    [Required]
    public double Latitude { get; set; }
    
    [Required]
    public double Longitude { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Address { get; set; } = string.Empty;
    
    [MaxLength(300)]
    public string? ExactAddress { get; set; }
    
    public DateTime? AvailableFrom { get; set; }
    public DateTime? AvailableUntil { get; set; }
    public DateTime? HarvestDate { get; set; }
    
    [Required]
    [MaxLength(20)]
    public string Type { get; set; } = "free";
    
    [MaxLength(200)]
    public string? TradeFor { get; set; }
    
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "available";
    
    public int Views { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}