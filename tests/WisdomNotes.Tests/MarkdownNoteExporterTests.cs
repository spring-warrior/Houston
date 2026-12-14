using WisdomNotes.Models;

namespace WisdomNotes.Tests;

public sealed class MarkdownNoteExporterTests
{
    [Fact]
    public void Generate_IncludesDateTimestampTagsAndText()
    {
        var note = new Note
        {
            Text = "Learning C# records helps with architecture.",
            CreatedAt = new DateTimeOffset(2026, 12, 14, 9, 30, 0, TimeSpan.FromHours(-5)),
            Tags = ["csharp", "programming"],
        };

        var markdown = MarkdownNoteExporter.Generate(
            [note],
            new DateTimeOffset(2026, 12, 14, 0, 0, 0, TimeSpan.Zero));

        Assert.Contains("# Wisdom Notes", markdown);
        Assert.Contains("Generated: 2026-12-14", markdown);
        Assert.Contains("Created: 2026-12-14 09:30:00 -05:00", markdown);
        Assert.Contains("- csharp", markdown);
        Assert.Contains("- programming", markdown);
        Assert.Contains(note.Text, markdown);
    }

    [Fact]
    public void Generate_EmptyCollectionReturnsValidMarkdown()
    {
        var markdown = MarkdownNoteExporter.Generate(
            [],
            new DateTimeOffset(2026, 12, 14, 0, 0, 0, TimeSpan.Zero));

        Assert.Contains("# Wisdom Notes", markdown);
        Assert.Contains("Generated: 2026-12-14", markdown);
        Assert.Contains("No notes to export.", markdown);
    }

    [Fact]
    public void Export_EmptyCollectionCreatesFileAndParentDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), "WisdomNotesTests", Guid.NewGuid().ToString("N"));
        var path = Path.Combine(directory, "empty.md");

        try
        {
            MarkdownNoteExporter.Export(path, []);

            var markdown = File.ReadAllText(path);
            Assert.Contains("# Wisdom Notes", markdown);
            Assert.Contains("No notes to export.", markdown);
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}
