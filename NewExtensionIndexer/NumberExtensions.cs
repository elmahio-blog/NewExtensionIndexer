namespace NewExtensionIndexer;

public static class NumberExtensions
{
    extension(IEnumerable<int> numbers)
    {
        public int this[int index] =>
            numbers.ElementAt(index);
    }
}