using WisdomNotes.Models;

namespace WisdomNotes.Storage;

public interface INoteStore
{
    IReadOnlyList<Note> Load();
    void Save(IReadOnlyList<Note> notes);
}
