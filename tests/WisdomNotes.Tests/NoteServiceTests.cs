using WisdomNotes.Models;
using WisdomNotes.Storage;

namespace WisdomNotes.Tests;

public sealed class NoteServiceTests
{
    [Fact]
    public void Add_ValidText_SavesAndReturnsNote()
    {
        var store = new InMemoryNoteStore();
        var service = new NoteService(store);

        var note = service.Add("  Capture the lesson  ");

        Assert.NotNull(note);
        Assert.Equal("Capture the lesson", note!.Text);
        Assert.NotEqual(Guid.Empty, note.Id);
        Assert.Single(store.SavedNotes);
        Assert.Equal("Capture the lesson", store.SavedNotes[0].Text);
    }

    [Fact]
    public void Add_EmptyOrWhitespace_ReturnsNullAndDoesNotSave()
    {
        var store = new InMemoryNoteStore();
        var service = new NoteService(store);

        var nullResult = service.Add(null);
        var emptyResult = service.Add("");
        var whitespaceResult = service.Add("   ");

        Assert.Null(nullResult);
        Assert.Null(emptyResult);
        Assert.Null(whitespaceResult);
        Assert.Empty(store.SavedNotes);
        Assert.Equal(0, service.Count);
    }

    [Fact]
    public void GetAll_ReturnsNotesNewestFirst()
    {
        var older = new Note { Text = "older", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) };
        var newer = new Note { Text = "newer", CreatedAt = new DateTimeOffset(2026, 2, 1, 0, 0, 0, TimeSpan.Zero) };
        var store = new InMemoryNoteStore([older, newer]);
        var service = new NoteService(store);

        var notes = service.GetAll();

        Assert.Equal(2, notes.Count);
        Assert.Equal("newer", notes[0].Text);
        Assert.Equal("older", notes[1].Text);
    }

    [Fact]
    public void Constructor_LoadsExistingNotes()
    {
        var existing = new List<Note> { new() { Text = "persisted" } };
        var store = new InMemoryNoteStore(existing);

        var service = new NoteService(store);

        Assert.Equal(1, service.Count);
        Assert.Equal("persisted", service.GetAll()[0].Text);
    }

    [Fact]
    public void Search_MatchesCaseInsensitivelyAndPartially()
    {
        var store = new InMemoryNoteStore([
            new Note { Text = "Read Deep Work", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
            new Note { Text = "Take a walk", CreatedAt = new DateTimeOffset(2026, 1, 2, 0, 0, 0, TimeSpan.Zero) },
        ]);
        var service = new NoteService(store);

        var matches = service.Search("deep");

        Assert.Single(matches);
        Assert.Equal("Read Deep Work", matches[0].Text);
    }

    [Fact]
    public void Search_ReturnsNewestFirst()
    {
        var store = new InMemoryNoteStore([
            new Note { Text = "Old lesson", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
            new Note { Text = "New lesson", CreatedAt = new DateTimeOffset(2026, 2, 1, 0, 0, 0, TimeSpan.Zero) },
        ]);
        var service = new NoteService(store);

        var matches = service.Search("lesson");

        Assert.Equal(2, matches.Count);
        Assert.Equal("New lesson", matches[0].Text);
        Assert.Equal("Old lesson", matches[1].Text);
    }

    [Fact]
    public void Search_NoMatchOrEmptyQuery_ReturnsEmpty()
    {
        var store = new InMemoryNoteStore([
            new Note { Text = "Something else" },
        ]);
        var service = new NoteService(store);

        Assert.Empty(service.Search("missing"));
        Assert.Empty(service.Search(""));
        Assert.Empty(service.Search("   "));
        Assert.Empty(service.Search(null));
    }

    [Fact]
    public void Add_PersistsAcrossServiceInstances()
    {
        var path = Path.Combine(Path.GetTempPath(), "WisdomNotesTests", Guid.NewGuid().ToString("N"), "notes.json");
        try
        {
            var store1 = new JsonNoteStore(path);
            var service1 = new NoteService(store1);
            service1.Add("remember this");

            var store2 = new JsonNoteStore(path);
            var service2 = new NoteService(store2);

            var notes = service2.GetAll();
            Assert.Single(notes);
            Assert.Equal("remember this", notes[0].Text);
        }
        finally
        {
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
            {
                Directory.Delete(dir, recursive: true);
            }
        }
    }

    private sealed class InMemoryNoteStore : INoteStore
    {
        private readonly List<Note> _notes;

        public InMemoryNoteStore(IEnumerable<Note>? initial = null)
        {
            _notes = initial?.ToList() ?? [];
        }

        public List<Note> SavedNotes { get; private set; } = [];

        public IReadOnlyList<Note> Load() => _notes.ToList();

        public void Save(IReadOnlyList<Note> notes)
        {
            SavedNotes = notes.ToList();
            _notes.Clear();
            _notes.AddRange(notes);
        }
    }
}
