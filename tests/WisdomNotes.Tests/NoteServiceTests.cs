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
    public void Add_NormalizesTagsAndRemovesDuplicates()
    {
        var store = new InMemoryNoteStore();
        var service = new NoteService(store);

        var note = service.Add("A useful note", tags: " CSharp, programming, csharp, , PROGRAMMING ");

        Assert.NotNull(note);
        Assert.Equal(["csharp", "programming"], note!.Tags);
        Assert.Equal(note.Tags, Assert.Single(store.SavedNotes).Tags);
    }

    [Fact]
    public void Update_ValidText_SavesUpdatedNoteAndPreservesIdentityAndCreationTime()
    {
        var createdAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var original = new Note { Text = "original", CreatedAt = createdAt };
        var store = new InMemoryNoteStore([original]);
        var service = new NoteService(store);

        var updated = service.Update(original.Id, "  revised note  ");

        Assert.NotNull(updated);
        Assert.Equal("revised note", updated!.Text);
        Assert.Equal(original.Id, updated.Id);
        Assert.Equal(createdAt, updated.CreatedAt);
        Assert.Single(store.SavedNotes);
        Assert.Equal("revised note", store.SavedNotes[0].Text);
    }

    [Fact]
    public void Update_UnknownIdOrEmptyText_ReturnsNullWithoutSaving()
    {
        var original = new Note { Text = "original" };
        var store = new InMemoryNoteStore([original]);
        var service = new NoteService(store);

        Assert.Null(service.Update(Guid.NewGuid(), "updated"));
        Assert.Null(service.Update(original.Id, " "));
        Assert.Null(service.Update(Guid.Empty, "updated"));

        Assert.Empty(store.SavedNotes);
        Assert.Equal("original", service.GetAll()[0].Text);
    }

    [Fact]
    public void Delete_ExistingNote_RemovesAndSavesIt()
    {
        var original = new Note { Text = "remove me" };
        var store = new InMemoryNoteStore([original]);
        var service = new NoteService(store);

        var deleted = service.Delete(original.Id);

        Assert.True(deleted);
        Assert.Equal(0, service.Count);
        Assert.Empty(store.SavedNotes);
    }

    [Fact]
    public void Delete_UnknownId_ReturnsFalseWithoutSaving()
    {
        var original = new Note { Text = "keep me" };
        var store = new InMemoryNoteStore([original]);
        var service = new NoteService(store);

        Assert.False(service.Delete(Guid.NewGuid()));
        Assert.False(service.Delete(Guid.Empty));

        Assert.Empty(store.SavedNotes);
        Assert.Equal("keep me", service.GetAll()[0].Text);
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
    public void Search_MatchesTagsCaseInsensitively()
    {
        var store = new InMemoryNoteStore([
            new Note { Text = "A useful note", Tags = ["programming"] },
            new Note { Text = "Take a walk" },
        ]);
        var service = new NoteService(store);

        var matches = service.Search("PROGRAM");

        Assert.Single(matches);
        Assert.Equal("A useful note", matches[0].Text);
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
            var store1 = new JsonNoteRepository(new JsonNoteStore(path));
            var service1 = new NoteService(store1);
            service1.Add("remember this");

            var store2 = new JsonNoteRepository(new JsonNoteStore(path));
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

    [Fact]
    public void UpdateAndDelete_PersistAcrossServiceInstances()
    {
        var path = Path.Combine(Path.GetTempPath(), "WisdomNotesTests", Guid.NewGuid().ToString("N"), "notes.json");
        try
        {
            var service1 = new NoteService(new JsonNoteRepository(new JsonNoteStore(path)));
            var note = service1.Add("original");
            Assert.NotNull(note);
            Assert.NotNull(service1.Update(note!.Id, "updated"));

            var service2 = new NoteService(new JsonNoteRepository(new JsonNoteStore(path)));
            Assert.Equal("updated", Assert.Single(service2.GetAll()).Text);
            Assert.True(service2.Delete(note.Id));

            var service3 = new NoteService(new JsonNoteRepository(new JsonNoteStore(path)));
            Assert.Empty(service3.GetAll());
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

    private sealed class InMemoryNoteStore : INoteRepository
    {
        private readonly List<Note> _notes;

        public InMemoryNoteStore(IEnumerable<Note>? initial = null)
        {
            _notes = initial?.ToList() ?? [];
        }

        public List<Note> SavedNotes { get; private set; } = [];

        public IReadOnlyList<Note> GetAll() => _notes.OrderByDescending(note => note.CreatedAt).ToList();

        public IReadOnlyList<Note> Search(string query) =>
            GetAll().Where(note =>
                note.Text.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                note.Tags.Any(tag => tag.Contains(query, StringComparison.OrdinalIgnoreCase))).ToList();

        public Note? Find(Guid id) => _notes.FirstOrDefault(note => note.Id == id);

        public void Add(Note note)
        {
            _notes.Add(note);
            SavedNotes = _notes.ToList();
        }

        public void Update(Note note)
        {
            var index = _notes.FindIndex(existing => existing.Id == note.Id);
            if (index >= 0)
            {
                _notes[index] = note;
                SavedNotes = _notes.ToList();
            }
        }

        public bool Delete(Guid id)
        {
            var deleted = _notes.RemoveAll(note => note.Id == id) > 0;
            if (deleted)
            {
                SavedNotes = _notes.ToList();
            }

            return deleted;
        }

        public int Count => _notes.Count;
    }
}
