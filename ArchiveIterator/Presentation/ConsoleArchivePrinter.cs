using ArchiveIterator.Iterators;
using ArchiveIterator.Models;

namespace ArchiveIterator.Presentation;

public static class ConsoleArchivePrinter
{
    public static void PrintScenario(string title, IIterator<Document> iterator)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {title} ===");

        while (iterator.HasNext())
        {
            var document = iterator.Next();
            Console.WriteLine($" -> {document}");
        }

        Console.WriteLine($"Completed: {(iterator as ArchiveIteratorBase)?.IsCompleted}");
    }
}
