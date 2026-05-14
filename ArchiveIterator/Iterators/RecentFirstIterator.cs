using ArchiveIterator.Models;

namespace ArchiveIterator.Iterators;

public sealed class RecentFirstIterator : ArchiveIteratorBase
{
    private readonly IReadOnlyList<Document> _documents;
    private readonly bool[] _visited;
    private readonly List<int> _history = [];
    private int _historyPosition = -1;

    public RecentFirstIterator(IReadOnlyList<Document> documents) : base("RecentFirst")
    {
        _documents = documents;
        _visited = new bool[documents.Count];
    }

    protected override bool CanMoveNext()
    {
        return _historyPosition + 1 < _history.Count || FindNewestIndex() is not null;
    }

    protected override Document MoveNextCore()
    {
        if (_historyPosition + 1 < _history.Count)
        {
            _historyPosition++;
            return SelectAt(_documents, _history[_historyPosition]);
        }

        var index = FindNewestIndex()
            ?? throw new InvalidOperationException("No recent documents left.");

        _visited[index] = true;
        _history.Add(index);
        _historyPosition++;
        return SelectAt(_documents, index);
    }

    protected override bool CanMovePrevious() => _historyPosition > 0;

    protected override Document MovePreviousCore()
    {
        _historyPosition--;
        return SelectAt(_documents, _history[_historyPosition]);
    }

    protected override void ResetCore()
    {
        Array.Fill(_visited, false);
        _history.Clear();
        _historyPosition = -1;
    }

    private int? FindNewestIndex()
    {
        int? newestIndex = null;

        for (var i = 0; i < _documents.Count; i++)
        {
            if (_visited[i])
            {
                continue;
            }

            if (newestIndex is null || _documents[i].CreatedAt > _documents[newestIndex.Value].CreatedAt)
            {
                newestIndex = i;
            }
        }

        return newestIndex;
    }
}
