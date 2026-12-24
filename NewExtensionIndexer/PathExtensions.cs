using NewExtensionIndexer.Models;
using Path = NewExtensionIndexer.Models.Path;

namespace NewExtensionIndexer;

public static class PathExtensions
{
    extension(Path path)
    {
        public Point this[int index]
        {
            get
            {
                ValidateIndex(path, index);

                int x = 0;
                int y = 0;

                for (int i = 0; i <= index; i++)
                {
                    x += path.Offsets[i].DX;
                    y += path.Offsets[i].DY;
                }

                return new Point(x, y);
            }

            set
            {
                ValidateIndex(path, index);

                int previousX = 0;
                int previousY = 0;

                for (int i = 0; i < index; i++)
                {
                    previousX += path.Offsets[i].DX;
                    previousY += path.Offsets[i].DY;
                }

                path.Offsets[index] =
                (
                    value.X - previousX,
                    value.Y - previousY
                );
            }
        }
    }

    private static void ValidateIndex(Path path, int index)
    {
        if (index < 0 || index >= path.Offsets.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }
}