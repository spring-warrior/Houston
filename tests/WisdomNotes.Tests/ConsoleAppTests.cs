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
        var input = new StringReader("1\nA small lesson\n\n2\n\n4\n");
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
        var input = new StringReader("3\ndeep\n\n4\n");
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
        var input = new StringReader("3\nmissing\n\n4\n");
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
        var input = new StringReader("1\n   \n\n4\n");
        var output = new StringWriter();
        var app = new ConsoleApp(service, input, output, clearScreen: false);

        app.Run();

        var text = output.ToString();
        Assert.Contains("Note was empty. Nothing saved.", text);
        Assert.Empty(store.SavedNotes);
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
        var input = new StringReader("9\n\n4\n");
        var output = new StringWriter();
        var app = new ConsoleApp(service, input, output, clearScreen: false);

        app.Run();

        Assert.Contains("Unknown option. Please choose 1-4.", output.ToString());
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
