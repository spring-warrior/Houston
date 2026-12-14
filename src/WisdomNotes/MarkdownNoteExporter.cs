using System.Globalization;
using System.Text;
using WisdomNotes.Models;

namespace WisdomNotes;

public static class MarkdownNoteExporter
{
    public static string Generate(IEnumerable<Note> notes, DateTimeOffset? generatedAt = null)
    {
        ArgumentNullException.ThrowIfNull(notes);

        var noteList = notes.ToList();
        var builder = new StringBuilder();
        builder.AppendLine("# Wisdom Notes");
        builder.AppendLine();
        builder.AppendLine($"Generated: {(generatedAt ?? DateTimeOffset.UtcNow).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");
        builder.AppendLine();

        if (noteList.Count == 0)
        {
            builder.AppendLine("No notes to export.");
            return builder.ToString();
        }

        foreach (var note in noteList)
        {
            builder.AppendLine("## Note");
            builder.AppendLine();
            builder.AppendLine($"Created: {note.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss zzz", CultureInfo.InvariantCulture)}");
            builder.AppendLine();
            builder.AppendLine("Tags:");
            if (note.Tags.Count == 0)
            {
                builder.AppendLine("- None");
            }
            else
            {
                foreach (var tag in note.Tags)
                {
                    builder.AppendLine($"- {tag}");
                }
            }

            builder.AppendLine();
            builder.AppendLine(note.Text);
            builder.AppendLine();
        }

        return builder.ToString();
    }

    public static void Export(string filePath, IEnumerable<Note> notes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(filePath, Generate(notes));
    }
}
