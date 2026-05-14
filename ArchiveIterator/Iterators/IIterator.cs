namespace ArchiveIterator.Iterators;

public interface IIterator<T>
{
    bool HasNext();
    T Next();
    void Reset();

    T? Current();
    bool HasPrevious();
    T Previous();
}
