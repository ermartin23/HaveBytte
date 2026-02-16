using System.ComponentModel.DataAnnotations;

namespace HaveBytte.Models;

public class Message
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public Guid ConversationId { get; set; }
    
    [Required]
    public Guid SenderId { get; set; }
    public User Sender { get; set; } = null!;
    
    [Required]
    public Guid ReceiverId { get; set; }
    
    public Guid? ListingId { get; set; }
    
    [Required]
    [MaxLength(2000)]
    public string Text { get; set; } = string.Empty;
    
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } = false;
}