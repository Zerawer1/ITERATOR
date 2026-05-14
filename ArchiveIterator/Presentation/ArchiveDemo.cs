using ArchiveIterator.Data;
using ArchiveIterator.Models;

namespace ArchiveIterator.Presentation;

public sealed class ArchiveDemo
{
    public void Run()
    {
        var archive = ArchiveSeeder.CreateDemoArchive();

        Console.WriteLine("Archive navigation with Iterator pattern");
        Console.WriteLine($"Documents in archive: {archive.Count}");

        ConsoleArchivePrinter.PrintScenario("Standard traversal", archive.CreateStandardIterator());
        ConsoleArchivePrinter.PrintScenario("Reverse traversal", archive.CreateReverseIterator());
        ConsoleArchivePrinter.PrintScenario("Only Finance category", archive.CreateCategoryIterator("Finance"));

        ConsoleArchivePrinter.PrintScenario(
            "High and critical priority",
            archive.CreateFilteredIterator(
                document => document.Priority >= DocumentPriority.High,
                "HighPriorityFilter"));

        ConsoleArchivePrinter.PrintScenario("Recent first", archive.CreateRecentFirstIterator());

        ConsoleArchivePrinter.PrintScenario(
            "Author + size filter",
            archive.CreateFilteredIterator(
                document => document.Author == "Max Orlov" && document.Size < 1_000_000,
                "AuthorAndSizeFilter"));
    }
}
