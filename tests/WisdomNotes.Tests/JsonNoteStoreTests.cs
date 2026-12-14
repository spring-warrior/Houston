using WisdomNotes.Models;
using WisdomNotes.Storage;

namespace WisdomNotes.Tests;

public sealed class JsonNoteStoreTests : IDisposable
{
    private readonly string _tempDir;

    public JsonNoteStoreTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "WisdomNotesTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    [Fact]
    public void Load_WhenFileDoesNotExist_ReturnsEmptyList()
    {
        var store = new JsonNoteStore(Path.Combine(_tempDir, "missing.json"));

        var notes = store.Load();

        Assert.Empty(notes);
    }

    [Fact]
    public void Save_ThenLoad_RoundTripsNotes()
    {
        var path = Path.Combine(_tempDir, "notes.json");
        var store = new JsonNoteStore(path);
        var original = new List<Note>
        {
            new() { Id = Guid.NewGuid(), Text = "First", CreatedAt = new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.Zero) },
            new() { Id = Guid.NewGuid(), Text = "Second", CreatedAt = new DateTimeOffset(2026, 1, 2, 10, 0, 0, TimeSpan.Zero), Tags = ["csharp", "learning"] },
        };

        store.Save(original);
        var loaded = store.Load();

        Assert.Equal(original.Count, loaded.Count);
        Assert.Equal(original[0].Id, loaded[0].Id);
        Assert.Equal(original[0].Text, loaded[0].Text);
        Assert.Equal(original[0].CreatedAt, loaded[0].CreatedAt);
        Assert.Equal(original[1].Text, loaded[1].Text);
        Assert.Equal(original[1].Tags, loaded[1].Tags);
    }

    [Fact]
    public void Load_WhenTagsAreMissing_UsesEmptyTags()
    {
        var path = Path.Combine(_tempDir, "legacy-notes.json");
        File.WriteAllText(path, """[{"id":"00000000-0000-0000-0000-000000000001","text":"legacy note","createdAt":"2026-01-01T00:00:00+00:00"}]""");
        var store = new JsonNoteStore(path);

        var note = Assert.Single(store.Load());

        Assert.Empty(note.Tags);
    }

    [Fact]
    public void Load_WhenFileIsCorrupt_ReturnsEmptyList()
    {
        var path = Path.Combine(_tempDir, "notes.json");
        File.WriteAllText(path, "{ this is not valid json");

        var store = new JsonNoteStore(path);
        var notes = store.Load();

        Assert.Empty(notes);
    }

    [Fact]
    public void Load_WhenFileIsEmpty_ReturnsEmptyList()
    {
        var path = Path.Combine(_tempDir, "notes.json");
        File.WriteAllText(path, "   ");

        var store = new JsonNoteStore(path);
        var notes = store.Load();

        Assert.Empty(notes);
    }

    [Fact]
    public void Save_CreatesMissingDirectory()
    {
        var path = Path.Combine(_tempDir, "nested", "deep", "notes.json");
        var store = new JsonNoteStore(path);

        store.Save([new Note { Text = "hello" }]);

        Assert.True(File.Exists(path));
        var loaded = store.Load();
        Assert.Single(loaded);
        Assert.Equal("hello", loaded[0].Text);
    }

    [Fact]
    public void Save_OverwritesExistingFile()
    {
        var path = Path.Combine(_tempDir, "notes.json");
        var store = new JsonNoteStore(path);

        store.Save([new Note { Text = "old" }]);
        store.Save([new Note { Text = "new" }]);

        var loaded = store.Load();
        Assert.Single(loaded);
        Assert.Equal("new", loaded[0].Text);
    }

    [Fact]
    public void Constructor_EmptyPath_Throws()
    {
        Assert.Throws<ArgumentException>(() => new JsonNoteStore(" "));
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }
        catch
        {
            // Best-effort test cleanup.
        }
    }
}
