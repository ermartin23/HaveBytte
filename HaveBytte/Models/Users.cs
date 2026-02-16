using System.ComponentModel.DataAnnotations;

namespace HaveBytte.Models;

public class User
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string DisplayName { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    
    public string? PhotoUrl { get; set; }
    
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? Address { get; set; }
    
    public double Rating { get; set; } = 0;
    public int TotalExchanges { get; set; } = 0;
    
    public bool IsVerified { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
}