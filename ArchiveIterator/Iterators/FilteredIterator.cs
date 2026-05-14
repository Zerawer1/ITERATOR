using ArchiveIterator.Models;

namespace ArchiveIterator.Iterators;

public class FilteredIterator : ArchiveIteratorBase
{
    private readonly IReadOnlyList<Document> _documents;
    private readonly Predicate<Document> _predicate;
    private readonly List<int> _visitedIndexes = [];
    private int _scanPosition;
    private int _historyPosition = -1;

    public FilteredIterator(
        IReadOnlyList<Document> documents,
        Predicate<Document> predicate,
        string name = "Filtered") : base(name)
    {
        _documents = documents;
        _predicate = predicate;
    }

    protected override bool CanMoveNext()
    {
        if (_historyPosition + 1 < _visitedIndexes.Count)
        {
            return true;
        }

        return FindNextIndex(_scanPosition) is not null;
    }

    protected override Document MoveNextCore()
    {
        if (_historyPosition + 1 < _visitedIndexes.Count)
        {
            _historyPosition++;
            return SelectAt(_documents, _visitedIndexes[_historyPosition]);
        }

        var nextIndex = FindNextIndex(_scanPosition)
            ?? throw new InvalidOperationException("No matching documents left.");

        _visitedIndexes.Add(nextIndex);
        _historyPosition++;
        _scanPosition = nextIndex + 1;

        return SelectAt(_documents, nextIndex);
    }

    protected override bool CanMovePrevious() => _historyPosition > 0;

    protected override Document MovePreviousCore()
    {
        _historyPosition--;
        return SelectAt(_documents, _visitedIndexes[_historyPosition]);
    }

    protected override void ResetCore()
    {
        _visitedIndexes.Clear();
        _scanPosition = 0;
        _historyPosition = -1;
    }

    private int? FindNextIndex(int startIndex)
    {
        for (var i = startIndex; i < _documents.Count; i++)
        {
            if (_predicate(_documents[i]))
            {
                return i;
            }
        }

        return null;
    }
}
