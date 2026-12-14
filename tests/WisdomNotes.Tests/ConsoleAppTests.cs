using WisdomNotes.Models;
using WisdomNotes.Storage;

namespace WisdomNotes.Tests;

public sealed class ConsoleAppTests
{
    [Fact]
    public void AddThenList_DisplaysSavedNote()
    {
        var store = new InMemoryNoteStore();
        var service = new NoteService(store);
        var input = new StringReader("1\nA small lesson\n\n\n2\n\n7\n");
        var output = new StringWriter();
        var app = new ConsoleApp(service, input, output, clearScreen: false);

        app.Run();

        var text = output.ToString();
        Assert.Contains("Note saved.", text);
        Assert.Contains("Your notes (1):", text);
        Assert.Contains("A small lesson", text);
    }

    [Fact]
    public void Search_FindsMatchingNoteCaseInsensitive()
    {
        var store = new InMemoryNoteStore([
            new Note { Text = "Read Deep Work", CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) },
            new Note { Text = "Take a walk", CreatedAt = new DateTimeOffset(2026, 1, 2, 0, 0, 0, TimeSpan.Zero) },
        ]);
        var service = new NoteService(store);
        var input = new StringReader("3\ndeep\n\n7\n");
        var output = new StringWriter();
        var app = new ConsoleApp(service, input, output, clearScreen: false);

        app.Run();

        var text = output.ToString();
        Assert.Contains("Found 1 match:", text);
        Assert.Contains("Read Deep Work", text);
        Assert.DoesNotContain("Take a walk", text);
    }

    [Fact]
    public void Search_NoMatch_ShowsMessage()
    {
        var store = new InMemoryNoteStore([new Note { Text = "Something else" }]);
        var service = new NoteService(store);
        var input = new StringReader("3\nmissing\n\n7\n");
        var output = new StringWriter();
        var app = new ConsoleApp(service, input, output, clearScreen: false);

        app.Run();

        Assert.Contains("No notes matched \"missing\".", output.ToString());
    }

    [Fact]
    public void BlankNote_IsRejected()
    {
        var store = new InMemoryNoteStore();
        var service = new NoteService(store);
        var input = new StringReader("1\n   \n\n7\n");
        var output = new StringWriter();
        var app = new ConsoleApp(service, input, output, clearScreen: false);

        app.Run();

        var text = output.ToString();
        Assert.Contains("Note was empty. Nothing saved.", text);
        Assert.Empty(store.SavedNotes);
    }

    [Fact]
    public void AddNote_AcceptsCommaSeparatedTags()
    {
        var service = new NoteService(new InMemoryNoteStore());
        var input = new StringReader("1\nA tagged note\nCSharp, learning\n\n7\n");
        var output = new StringWriter();
        var app = new ConsoleApp(service, input, output, clearScreen: false);

        app.Run();

        Assert.Equal(["csharp", "learning"], Assert.Single(service.GetAll()).Tags);
    }

    [Fact]
    public void ExportMarkdown_WritesAllNotesToSelectedPath()
    {
        var directory = Path.Combine(Path.GetTempPath(), "WisdomNotesTests", Guid.NewGuid().ToString("N"));
        var path = Path.Combine(directory, "notes.md");
        var service = new NoteService(new InMemoryNoteStore([
            new Note { Text = "A note to export", Tags = ["learning"] },
        ]));
        var input = new StringReader($"6\n{path}\n\n7\n");
        var output = new StringWriter();
        var app = new ConsoleApp(service, input, output, clearScreen: false);

        try
        {
            app.Run();

            var markdown = File.ReadAllText(path);
            Assert.Contains("# Wisdom Notes", markdown);
            Assert.Contains("A note to export", markdown);
            Assert.Contains("- learning", markdown);
            Assert.Contains("Notes exported to", output.ToString());
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    [Fact]
    public void EofInput_ExitsGracefully()
    {
        var store = new InMemoryNoteStore();
        var service = new NoteService(store);
        var input = new StringReader(""); // immediate EOF
        var output = new StringWriter();
        var app = new ConsoleApp(service, input, output, clearScreen: false);

        app.Run(); // should not throw

        Assert.Contains("=== Wisdom Notes ===", output.ToString());
    }

    [Fact]
    public void UnknownOption_ShowsMessage()
    {
        var store = new InMemoryNoteStore();
        var service = new NoteService(store);
        var input = new StringReader("9\n\n7\n");
        var output = new StringWriter();
        var app = new ConsoleApp(service, input, output, clearScreen: false);

        app.Run();

        Assert.Contains("Unknown option. Please choose 1-7.", output.ToString());
    }

    [Fact]
    public void UpdateNote_UsesDisplayedIdAndShowsUpdatedText()
    {
        var note = new Note { Text = "before" };
        var store = new InMemoryNoteStore([note]);
        var service = new NoteService(store);
        var input = new StringReader($"4\n{note.Id.ToString("N")[..8]}\nafter\n\n7\n");
        var output = new StringWriter();
        var app = new ConsoleApp(service, input, output, clearScreen: false);

        app.Run();

        Assert.Contains("Note updated.", output.ToString());
        Assert.Equal("after", Assert.Single(service.GetAll()).Text);
    }

    [Fact]
    public void UpdateNote_EmptyIdDoesNotSelectNote()
    {
        var note = new Note { Text = "before" };
        var service = new NoteService(new InMemoryNoteStore([note]));
        var input = new StringReader("4\n\n\n7\n");
        var output = new StringWriter();
        var app = new ConsoleApp(service, input, output, clearScreen: false);

        app.Run();

        Assert.Contains("Note ID was empty.", output.ToString());
        Assert.Equal("before", Assert.Single(service.GetAll()).Text);
    }

    [Fact]
    public void DeleteNote_RequiresConfirmation()
    {
        var note = new Note { Text = "keep this" };
        var store = new InMemoryNoteStore([note]);
        var service = new NoteService(store);
        var input = new StringReader($"5\n{note.Id.ToString("N")[..8]}\nn\n\n7\n");
        var output = new StringWriter();
        var app = new ConsoleApp(service, input, output, clearScreen: false);

        app.Run();

        Assert.Contains("Deletion cancelled.", output.ToString());
        Assert.Equal("keep this", Assert.Single(service.GetAll()).Text);
    }

    [Fact]
    public void DeleteNote_Confirmed_RemovesNote()
    {
        var note = new Note { Text = "remove this" };
        var store = new InMemoryNoteStore([note]);
        var service = new NoteService(store);
        var input = new StringReader($"5\n{note.Id.ToString("N")[..8]}\ny\n\n7\n");
        var output = new StringWriter();
        var app = new ConsoleApp(service, input, output, clearScreen: false);

        app.Run();

        Assert.Contains("Note deleted.", output.ToString());
        Assert.Empty(service.GetAll());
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
