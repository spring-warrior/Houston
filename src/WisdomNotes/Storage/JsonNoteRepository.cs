using WisdomNotes.Models;

namespace WisdomNotes.Storage;

public sealed class JsonNoteRepository : INoteRepository
{
    private readonly INoteStore _store;

    public JsonNoteRepository(INoteStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public IReadOnlyList<Note> GetAll() => OrderNewestFirst(_store.Load());

    public IReadOnlyList<Note> Search(string query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return OrderNewestFirst(_store.Load().Where(note =>
            note.Text.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            note.Tags.Any(tag => tag.Contains(query, StringComparison.OrdinalIgnoreCase))));
    }

    public Note? Find(Guid id) => _store.Load().FirstOrDefault(note => note.Id == id);

    public void Add(Note note)
    {
        ArgumentNullException.ThrowIfNull(note);
        var notes = _store.Load().ToList();
        notes.Add(note);
        _store.Save(notes);
    }

    public void Update(Note note)
    {
        ArgumentNullException.ThrowIfNull(note);
        var notes = _store.Load().ToList();
        var index = notes.FindIndex(existing => existing.Id == note.Id);
        if (index >= 0)
        {
            notes[index] = note;
            _store.Save(notes);
        }
    }

    public bool Delete(Guid id)
    {
        var notes = _store.Load().ToList();
        var removed = notes.RemoveAll(note => note.Id == id) > 0;
        if (removed)
        {
            _store.Save(notes);
        }

        return removed;
    }

    public int Count => _store.Load().Count;

    private static IReadOnlyList<Note> OrderNewestFirst(IEnumerable<Note> notes) =>
        notes.OrderByDescending(note => note.CreatedAt).ToList();
}
