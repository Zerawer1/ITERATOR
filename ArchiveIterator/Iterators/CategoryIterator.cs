using ArchiveIterator.Models;

namespace ArchiveIterator.Iterators;

public sealed class CategoryIterator : FilteredIterator
{
    public CategoryIterator(IReadOnlyList<Document> documents, string category)
        : base(
            documents,
            document => document.Category.Equals(category, StringComparison.OrdinalIgnoreCase),
            $"Category:{category}")
    {
    }
}
