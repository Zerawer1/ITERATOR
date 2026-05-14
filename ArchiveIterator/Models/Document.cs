namespace ArchiveIterator.Models;

public sealed class Document
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required string Author { get; init; }
    public required string Category { get; init; }
    public required DateTime CreatedAt { get; init; }
    public required DocumentPriority Priority { get; init; }
    public required IReadOnlyList<string> Tags { get; init; }
    public required long Size { get; init; }

    public override string ToString()
    {
        return $"{Title} | {Category} | {Author} | {Priority} | {CreatedAt:yyyy-MM-dd} | {Size / 1024} KB";
    }
}
