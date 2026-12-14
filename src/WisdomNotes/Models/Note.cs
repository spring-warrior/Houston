namespace WisdomNotes.Models;

public sealed record Note
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Text { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public IReadOnlyList<string> Tags { get; init; } = [];
}
