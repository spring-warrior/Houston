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
        var path = storagePath ?? SqliteNoteRepository.GetDefaultPath();
        var legacyJsonPath = Path.ChangeExtension(path, ".json");
        if (string.Equals(Path.GetExtension(path), ".json", StringComparison.OrdinalIgnoreCase))
        {
            legacyJsonPath = path;
            path = Path.ChangeExtension(path, ".db");
        }

        var repository = new SqliteNoteRepository(path, legacyJsonPath);
        var service = new NoteService(repository);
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
            _output.WriteLine("4. Edit note");
            _output.WriteLine("5. Delete note");
            _output.WriteLine("6. Export Markdown");
            _output.WriteLine("7. Exit");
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
                UpdateNote();
                return false;
            case "5":
                DeleteNote();
                return false;
            case "6":
                ExportMarkdown();
                return false;
            case "7":
                return true;
            default:
                _output.WriteLine("Unknown option. Please choose 1-7.");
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

        _output.Write("Enter tags (comma-separated, optional): ");
        var tags = ReadLine();
        if (tags is null)
        {
            _output.WriteLine("No input received. Nothing saved.");
            return;
        }

        var note = _service.Add(text, tags: tags);
        if (note is null)
        {
            _output.WriteLine("Note was empty. Nothing saved.");
            return;
        }

        _output.WriteLine("Note saved.");
    }

    private void UpdateNote()
    {
        var note = SelectNote();
        if (note is null)
        {
            return;
        }

        _output.Write("Enter updated note: ");
        var text = ReadLine();
        if (text is null)
        {
            _output.WriteLine("No input received. Nothing changed.");
            return;
        }

        if (_service.Update(note.Id, text) is null)
        {
            _output.WriteLine("Note was empty. Nothing changed.");
            return;
        }

        _output.WriteLine("Note updated.");
    }

    private void DeleteNote()
    {
        var note = SelectNote();
        if (note is null)
        {
            return;
        }

        _output.Write($"Delete note \"{note.Text}\"? (y/N): ");
        var confirmation = ReadLine();
        if (confirmation is null)
        {
            _output.WriteLine("No input received. Note was not deleted.");
            return;
        }

        if (!string.Equals(confirmation.Trim(), "y", StringComparison.OrdinalIgnoreCase))
        {
            _output.WriteLine("Deletion cancelled.");
            return;
        }

        _service.Delete(note.Id);
        _output.WriteLine("Note deleted.");
    }

    private Note? SelectNote()
    {
        var notes = _service.GetAll();
        if (notes.Count == 0)
        {
            _output.WriteLine("No notes available.");
            return null;
        }

        _output.WriteLine($"Your notes ({notes.Count}):");
        foreach (var note in notes)
        {
            PrintNote(note);
        }

        _output.Write("Enter note ID: ");
        var id = ReadLine();
        if (id is null)
        {
            _output.WriteLine("No input received.");
            return null;
        }

        var idPrefix = id.Trim();
        if (idPrefix.Length == 0)
        {
            _output.WriteLine("Note ID was empty.");
            return null;
        }

        var matches = notes
            .Where(note => note.Id.ToString("N").StartsWith(idPrefix, StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (matches.Count == 0)
        {
            _output.WriteLine("No note found with that ID.");
            return null;
        }

        if (matches.Count > 1)
        {
            _output.WriteLine("That ID is ambiguous. Enter more characters.");
            return null;
        }

        return matches[0];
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

    private void ExportMarkdown()
    {
        _output.Write("Export file path: ");
        var path = ReadLine();
        if (path is null)
        {
            _output.WriteLine("No input received. Nothing exported.");
            return;
        }

        if (string.IsNullOrWhiteSpace(path))
        {
            _output.WriteLine("Export path was empty. Nothing exported.");
            return;
        }

        try
        {
            MarkdownNoteExporter.Export(path.Trim(), _service.GetAll());
            _output.WriteLine($"Notes exported to \"{path.Trim()}\".");
        }
        catch (IOException)
        {
            _output.WriteLine("Could not write the Markdown export file.");
        }
        catch (UnauthorizedAccessException)
        {
            _output.WriteLine("You do not have permission to write the Markdown export file.");
        }
    }

    private void PrintNote(Note note)
    {
        var timestamp = note.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
        var shortId = note.Id.ToString("N")[..8];
        var tags = note.Tags.Count > 0 ? $" [tags: {string.Join(", ", note.Tags)}]" : string.Empty;
        _output.WriteLine($"- [{timestamp}] ({shortId}) {note.Text}{tags}");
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
