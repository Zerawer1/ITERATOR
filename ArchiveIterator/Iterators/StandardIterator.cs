using ArchiveIterator.Models;

namespace ArchiveIterator.Iterators;

public sealed class StandardIterator : ArchiveIteratorBase
{
    private readonly IReadOnlyList<Document> _documents;
    private int _position;

    public StandardIterator(IReadOnlyList<Document> documents) : base("Standard")
    {
        _documents = documents;
    }

    protected override bool CanMoveNext() => _position < _documents.Count;

    protected override Document MoveNextCore()
    {
        return SelectAt(_documents, _position++);
    }

    protected override bool CanMovePrevious() => _position > 1;

    protected override Document MovePreviousCore()
    {
        _position -= 2;
        return SelectAt(_documents, _position++);
    }

    protected override void ResetCore()
    {
        _position = 0;
    }
}
