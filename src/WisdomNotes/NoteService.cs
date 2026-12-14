using WisdomNotes.Models;
using WisdomNotes.Storage;

namespace WisdomNotes;

public sealed class NoteService
{
    private readonly INoteStore _store;
    private readonly List<Note> _notes;

    public NoteService(INoteStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _notes = _store.Load().ToList();
    }

    public IReadOnlyList<Note> GetAll()
    {
        return OrderNewestFirst(_notes);
    }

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

        _notes.Add(note);
        _store.Save(_notes);
        return note;
    }

    public Note? Update(Guid id, string? text)
    {
        if (id == Guid.Empty || string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var index = _notes.FindIndex(note => note.Id == id);
        if (index < 0)
        {
            return null;
        }

        var updatedNote = _notes[index] with { Text = text.Trim() };
        _notes[index] = updatedNote;
        _store.Save(_notes);
        return updatedNote;
    }

    public bool Delete(Guid id)
    {
        if (id == Guid.Empty)
        {
            return false;
        }

        var index = _notes.FindIndex(note => note.Id == id);
        if (index < 0)
        {
            return false;
        }

        _notes.RemoveAt(index);
        _store.Save(_notes);
        return true;
    }

    public IReadOnlyList<Note> Search(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return [];
        }

        var term = query.Trim();
        var matches = _notes.Where(n =>
            n.Text.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            n.Tags.Any(tag => tag.Contains(term, StringComparison.OrdinalIgnoreCase)));
        return OrderNewestFirst(matches);
    }

    public int Count => _notes.Count;

    private static IReadOnlyList<Note> OrderNewestFirst(IEnumerable<Note> notes)
    {
        return notes
            .OrderByDescending(n => n.CreatedAt)
            .ToList();
    }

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
