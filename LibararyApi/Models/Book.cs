namespace LibararyApi.Models;

public record Book
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string ISBN { get; init; } = string.Empty;
    public int PublishedYear { get; init; }
    public bool IsAvailable { get; init; } = true;
}