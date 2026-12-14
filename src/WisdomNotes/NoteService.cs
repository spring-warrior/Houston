using WisdomNotes.Models;
using WisdomNotes.Storage;

namespace WisdomNotes;

public sealed class NoteService
{
    private readonly INoteRepository _repository;

    public NoteService(INoteRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public IReadOnlyList<Note> GetAll() => _repository.GetAll();

    public Note? Add(string? text, DateTimeOffset? createdAt = null, string? tags = null)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var note = new Note
        {
            Text = text.Trim(),
            CreatedAt = createdAt ?? DateTimeOffset.UtcNow,
            Tags = NormalizeTags(tags),
        };

        _repository.Add(note);
        return note;
    }

    public Note? Update(Guid id, string? text)
    {
        if (id == Guid.Empty || string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var existing = _repository.Find(id);
        if (existing is null)
        {
            return null;
        }

        var updatedNote = existing with { Text = text.Trim() };
        _repository.Update(updatedNote);
        return updatedNote;
    }

    public bool Delete(Guid id)
    {
        if (id == Guid.Empty)
        {
            return false;
        }

        return _repository.Delete(id);
    }

    public IReadOnlyList<Note> Search(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return [];
        }

        return _repository.Search(query.Trim());
    }

    public int Count => _repository.Count;

    private static IReadOnlyList<string> NormalizeTags(string? tags)
    {
        if (string.IsNullOrWhiteSpace(tags))
        {
            return [];
        }

        return tags
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(tag => tag.ToLowerInvariant())
            .Distinct(StringComparer.Ordinal)
            .ToList();
    }
}
