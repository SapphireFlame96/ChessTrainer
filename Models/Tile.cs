using System.Drawing;

namespace ChessTrainer.Models
{
    public class Tile
    {
        public ChessCoordinate Coordinate { get; init; }
        public Color Color { get; init; }
        public bool IsLightTile => (Coordinate.Rank + Coordinate.File) % 2 == 1;

        private Tile(ChessCoordinate location, Color color)
        {
            Coordinate = location;
            Color = color;
        }

        public static Tile Create(ChessCoordinate location, Color color)
        {
            ArgumentNullException.ThrowIfNull(location);

            if (color.IsEmpty)
                throw new ArgumentNullException(nameof(color));

            bool isLightTile = (location.Rank + location.File) % 2 == 1;
            
            return new Tile(location, color);
        }
    }
}