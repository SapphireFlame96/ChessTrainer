using System.Drawing;

namespace ChessTrainer.Models
{
    public class Board
    {
        public List<Tile> Tiles { get; init; }

        private Board(List<Tile> tiles)
        {
            Tiles = tiles;
        }

        public static Board Create(Color lightColor, Color darkColor)
        {
            var tiles = new List<Tile>();
            for (int rank = 7; rank >= 0; rank--)
            {
                for (int file = 0; file < 8; file++)
                {
                    var coordinate = ChessCoordinate.FromCoordinates(rank, file);

                    var color = (rank + file) % 2 == 1 ? lightColor : darkColor;

                    tiles.Add(Tile.Create(coordinate, color));
                }
            }
            return new Board(tiles);
        }
    }
}