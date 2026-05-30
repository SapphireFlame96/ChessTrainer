# ChessTrainer

ChessTrainer is a simple .NET 10 console application for practicing chess board coordinates. The program highlights a random square on a text-based chessboard and asks the user to enter the correct algebraic notation (for example, `e4`).

## Features

- Generates an 8x8 chessboard in the console
- Randomly selects a target tile
- Displays the board with the target tile highlighted
- Accepts user input in standard chess notation (`a1` through `h8`)
- Validates the notation and returns whether the answer is correct

## Project Structure

- `Program.cs` - application entry point and game loop
- `Models/Board.cs` - board generation and tile collection
- `Models/ChessCoordinate.cs` - coordinate parsing and notation handling
- `Models/Tile.cs` - tile representation and tile color logic
- `ChessTrainer.csproj` - .NET project configuration

## Requirements

- .NET 10 SDK

## Build and Run

From the project root directory:

```powershell
dotnet build
dotnet run
```

## How to Use

1. Run the application.
2. The console displays a board and prompts you to find the highlighted tile.
3. Enter the coordinate in algebraic notation, e.g. `d5`.
4. The app responds with `Correct!` or `Wrong!`.

## Notes

- Input is case-insensitive.
- Invalid notation formats are handled with user-friendly error messages.
