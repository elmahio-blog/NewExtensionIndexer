namespace NewExtensionIndexer;
public static class SequenceExtensions
{
    extension<T>(IEnumerable<T> sequence)
    {
        public T this[int index] => sequence.ElementAt(index);
    }
}