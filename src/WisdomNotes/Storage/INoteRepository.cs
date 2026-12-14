using WisdomNotes.Models;

namespace WisdomNotes.Storage;

public interface INoteRepository
{
    IReadOnlyList<Note> GetAll();
    IReadOnlyList<Note> Search(string query);
    Note? Find(Guid id);
    void Add(Note note);
    void Update(Note note);
    bool Delete(Guid id);
    int Count { get; }
}
