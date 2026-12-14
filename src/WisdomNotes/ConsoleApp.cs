using WisdomNotes.Models;
using WisdomNotes.Storage;

namespace WisdomNotes;

public sealed class ConsoleApp
{
    private readonly NoteService _service;
    private readonly TextReader _input;
    private readonly TextWriter _output;
    private readonly bool _clearScreen;

    public ConsoleApp(NoteService service, TextReader input, TextWriter output, bool clearScreen = true)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _input = input ?? throw new ArgumentNullException(nameof(input));
        _output = output ?? throw new ArgumentNullException(nameof(output));
        _clearScreen = clearScreen;
    }

    public static ConsoleApp CreateDefault(string? storagePath = null)
    {
        var path = storagePath ?? JsonNoteStore.GetDefaultPath();
        var store = new JsonNoteStore(path);
        var service = new NoteService(store);
        return new ConsoleApp(service, Console.In, Console.Out, clearScreen: !Console.IsOutputRedirected);
    }

    public void Run()
    {
        while (true)
        {
            TryClear();

            _output.WriteLine("=== Wisdom Notes ===");
            _output.WriteLine("1. Add note");
            _output.WriteLine("2. List notes");
            _output.WriteLine("3. Search notes");
            _output.WriteLine("4. Exit");
            _output.WriteLine();
            _output.Write("Choose: ");

            var choice = ReadLine();
            if (choice is null)
            {
                // End of input (e.g. piped/redirected). Exit gracefully.
                return;
            }

            var shouldExit = HandleChoice(choice.Trim());
            if (shouldExit)
            {
                return;
            }

            _output.WriteLine();
            _output.WriteLine("Press Enter to continue...");
            if (ReadLine() is null)
            {
                return;
            }
        }
    }

    private bool HandleChoice(string choice)
    {
        switch (choice)
        {
            case "1":
                AddNote();
                return false;
            case "2":
                ListNotes();
                return false;
            case "3":
                SearchNotes();
                return false;
            case "4":
                return true;
            default:
                _output.WriteLine("Unknown option. Please choose 1-4.");
                return false;
        }
    }

    private void AddNote()
    {
        _output.Write("Enter note: ");
        var text = ReadLine();
        if (text is null)
        {
            _output.WriteLine("No input received. Nothing saved.");
            return;
        }

        var note = _service.Add(text);
        if (note is null)
        {
            _output.WriteLine("Note was empty. Nothing saved.");
            return;
        }

        _output.WriteLine("Note saved.");
    }

    private void ListNotes()
    {
        _output.WriteLine();
        var notes = _service.GetAll();
        if (notes.Count == 0)
        {
            _output.WriteLine("No notes yet. Add your first note from the menu.");
            return;
        }

        _output.WriteLine($"Your notes ({notes.Count}):");
        foreach (var note in notes)
        {
            PrintNote(note);
        }
    }

    private void SearchNotes()
    {
        _output.Write("Search for: ");
        var query = ReadLine();
        if (query is null)
        {
            _output.WriteLine();
            _output.WriteLine("No input received.");
            return;
        }

        if (string.IsNullOrWhiteSpace(query))
        {
            _output.WriteLine("Search term was empty.");
            return;
        }

        var matches = _service.Search(query);
        _output.WriteLine();
        if (matches.Count == 0)
        {
            _output.WriteLine($"No notes matched \"{query.Trim()}\".");
            return;
        }

        var label = matches.Count == 1 ? "match" : "matches";
        _output.WriteLine($"Found {matches.Count} {label}:");
        foreach (var note in matches)
        {
            PrintNote(note);
        }
    }

    private void PrintNote(Note note)
    {
        var timestamp = note.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
        var shortId = note.Id.ToString("N")[..8];
        _output.WriteLine($"- [{timestamp}] ({shortId}) {note.Text}");
    }

    private string? ReadLine()
    {
        return _input.ReadLine();
    }

    private void TryClear()
    {
        if (!_clearScreen)
        {
            return;
        }

        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // Ignore when there is no console buffer (e.g. redirected output).
        }
    }
}
