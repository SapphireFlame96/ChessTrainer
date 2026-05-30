using System.Drawing;
using ChessTrainer.Models;

Board board = Board.Create(Color.White, Color.DarkCyan);

Random random = new();
var target = board.Tiles[random.Next(board.Tiles.Count)];

Console.WriteLine($"Find the highlighted tile: {target.Coordinate}");
PrintBoardToConsole(board, target);

string? input;
while (true)
{
    Console.WriteLine("Please enter a valid coordinate (e.g., e4):");
    input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    input = input.Trim().ToLowerInvariant();

    try
    {
        if (ChessCoordinate.FromNotation(input) == target.Coordinate)
            Console.WriteLine("Correct!");
        else
            Console.WriteLine("Wrong!");

        break;
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Invalid coordinate format: {ex.Message}");
    }
}

static void PrintBoardToConsole(Board board, Tile? target)
{
    foreach (var tile in board.Tiles)
    {
        if (tile.Coordinate.Rank == 7 && tile.Coordinate.File == 0)
            Console.WriteLine("  a b c d e f g h");

        if (tile.Coordinate.File == 0)
            Console.Write($"{tile.Coordinate.Rank + 1} ");

        if (target is not null && tile.Coordinate == target.Coordinate)
            Console.ForegroundColor = ConsoleColor.Red;
        else
            Console.ForegroundColor = tile.IsLightTile ? ConsoleColor.White : ConsoleColor.DarkCyan;

        Console.Write("■ ");
        Console.ResetColor();

        if (tile.Coordinate.File == 7)
            Console.WriteLine($"{tile.Coordinate.Rank + 1} ");

        if (tile.Coordinate.Rank == 0 && tile.Coordinate.File == 7)
            Console.WriteLine("  a b c d e f g h");
    }
}