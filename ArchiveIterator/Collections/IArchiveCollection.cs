using ArchiveIterator.Iterators;

namespace ArchiveIterator.Collections;

public interface IArchiveCollection<T>
{
    IIterator<T> CreateIterator();
}
