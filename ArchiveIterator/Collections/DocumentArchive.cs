using ArchiveIterator.Iterators;
using ArchiveIterator.Models;

namespace ArchiveIterator.Collections;

public sealed class DocumentArchive : IArchiveCollection<Document>
{
    private readonly List<Document> _documents = [];

    public int Count => _documents.Count;

    public void Add(Document document)
    {
        _documents.Add(document);
    }

    public IIterator<Document> CreateIterator()
    {
        return CreateStandardIterator();
    }

    public IIterator<Document> CreateStandardIterator()
    {
        return new StandardIterator(_documents);
    }

    public IIterator<Document> CreateReverseIterator()
    {
        return new ReverseIterator(_documents);
    }

    public IIterator<Document> CreatePriorityIterator()
    {
        return new PriorityIterator(_documents);
    }

    public IIterator<Document> CreateCategoryIterator(string category)
    {
        return new CategoryIterator(_documents, category);
    }

    public IIterator<Document> CreateRecentFirstIterator()
    {
        return new RecentFirstIterator(_documents);
    }

    public IIterator<Document> CreateFilteredIterator(Predicate<Document> predicate, string name = "CustomFilter")
    {
        return new FilteredIterator(_documents, predicate, name);
    }

    public IIterator<Document> CreateAuthorIterator(string author)
    {
        return CreateFilteredIterator(
            document => document.Author.Equals(author, StringComparison.OrdinalIgnoreCase),
            $"Author:{author}");
    }

    public IIterator<Document> CreateTagIterator(string tag)
    {
        return CreateFilteredIterator(
            document => document.Tags.Any(item => item.Equals(tag, StringComparison.OrdinalIgnoreCase)),
            $"Tag:{tag}");
    }

    public IIterator<Document> CreateSizeRangeIterator(long minSize, long maxSize)
    {
        return CreateFilteredIterator(
            document => document.Size >= minSize && document.Size <= maxSize,
            "SizeRange");
    }

    public IIterator<Document> CreateDateRangeIterator(DateTime from, DateTime to)
    {
        return CreateFilteredIterator(
            document => document.CreatedAt >= from && document.CreatedAt <= to,
            "DateRange");
    }
}
