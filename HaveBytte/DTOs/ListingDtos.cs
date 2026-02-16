namespace HaveBytte.DTOs;

public record CreateListingDto(
    Guid UserId,
    string Title,
    string? Description,
    string Category,
    string Quantity,
    List<string>? Photos,
    double Latitude,
    double Longitude,
    string Address,
    string? ExactAddress,
    string Type,
    string? TradeFor,
    DateTime? AvailableFrom,
    DateTime? AvailableUntil,
    DateTime? HarvestDate
);

public record UpdateListingDto(
    string? Title,
    string? Description,
    string? Quantity,
    string? Status
);

public record ListingDto
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string Category { get; init; } = string.Empty;
    public string Quantity { get; init; } = string.Empty;
    public List<string> Photos { get; init; } = new();
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public string Address { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public string? TradeFor { get; init; }
    public string Status { get; init; } = string.Empty;
    public int Views { get; init; }
    public DateTime CreatedAt { get; init; }
    public UserDto? User { get; init; }
}

public record UserDto
{
    public Guid Id { get; init; }
    public string DisplayName { get; init; } = string.Empty;
    public string? PhotoUrl { get; init; }
    public double Rating { get; init; }
}