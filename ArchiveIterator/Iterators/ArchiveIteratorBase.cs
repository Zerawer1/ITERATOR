using ArchiveIterator.Models;

namespace ArchiveIterator.Iterators;

public abstract class ArchiveIteratorBase : IIterator<Document>
{
    private readonly string _name;
    private bool _archiveOpened;
    private Document? _current;

    protected ArchiveIteratorBase(string name)
    {
        _name = name;
    }

    public bool IsCompleted { get; private set; }

    public bool HasNext()
    {
        EnsureArchiveOpened();
        IsCompleted = !CanMoveNext();
        return !IsCompleted;
    }

    public Document Next()
    {
        EnsureArchiveOpened();

        if (!CanMoveNext())
        {
            IsCompleted = true;
            throw new InvalidOperationException($"Iterator '{_name}' has reached the end of the archive.");
        }

        _current = MoveNextCore();
        Log($"Returning document: {_current.Title}");
        Log("Moving to next item");
        return _current;
    }

    public Document? Current()
    {
        return _current;
    }

    public bool HasPrevious()
    {
        return CanMovePrevious();
    }

    public Document Previous()
    {
        if (!CanMovePrevious())
        {
            throw new InvalidOperationException($"Iterator '{_name}' is at the beginning of the archive.");
        }

        _current = MovePreviousCore();
        Log($"Returning previous document: {_current.Title}");
        return _current;
    }

    public void Reset()
    {
        ResetCore();
        _current = null;
        IsCompleted = false;
        _archiveOpened = false;
        Log("Reset");
    }

    protected abstract bool CanMoveNext();
    protected abstract Document MoveNextCore();
    protected abstract bool CanMovePrevious();
    protected abstract Document MovePreviousCore();
    protected abstract void ResetCore();

    protected static Document SelectAt(IReadOnlyList<Document> documents, int index)
    {
        return documents[index];
    }

    private void EnsureArchiveOpened()
    {
        if (_archiveOpened)
        {
            return;
        }

        _archiveOpened = true;
        Log("Opening archive");
    }

    private void Log(string message)
    {
        Console.WriteLine($"[Iterator:{_name}] {message}");
    }
}
