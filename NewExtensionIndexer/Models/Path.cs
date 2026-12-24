namespace NewExtensionIndexer.Models;

public class Path
{
    public List<(int DX, int DY)> Offsets { get; } = [];

    public Path(List<(int DX, int DY)> offsets)
    {
        Offsets = offsets;
    }
}