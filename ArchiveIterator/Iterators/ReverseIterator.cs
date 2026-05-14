using ArchiveIterator.Models;

namespace ArchiveIterator.Iterators;

public sealed class ReverseIterator : ArchiveIteratorBase
{
    private readonly IReadOnlyList<Document> _documents;
    private int _position;

    public ReverseIterator(IReadOnlyList<Document> documents) : base("Reverse")
    {
        _documents = documents;
        _position = documents.Count - 1;
    }

    protected override bool CanMoveNext() => _position >= 0;

    protected override Document MoveNextCore()
    {
        return SelectAt(_documents, _position--);
    }

    protected override bool CanMovePrevious() => _position < _documents.Count - 2;

    protected override Document MovePreviousCore()
    {
        _position += 2;
        return SelectAt(_documents, _position--);
    }

    protected override void ResetCore()
    {
        _position = _documents.Count - 1;
    }
}
