namespace ChessTrainer.Models
{
    public sealed record ChessCoordinate
    {

        /// <summary>
        /// The file (column) of the chessboard, where 0 corresponds to 'a' and 7 corresponds to 'h'.
        /// </summary>
        public int File { get; init; }

        /// <summary>
        /// The rank (row) of the chessboard, where 0 corresponds to '1' and 7 corresponds to '8'.
        /// </summary>
        public int Rank { get; init; }

        private ChessCoordinate(int file, int rank)
        {
            File = file;
            Rank = rank;
        }

        /// <summary>
        /// Creates a ChessCoordinate from standard algebraic notation (e.g., "e4", "a1", "h8").
        /// </summary>
        /// <param name="notation"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static ChessCoordinate FromNotation(string notation)
        {
            if (notation.Length != 2)
                throw new ArgumentException("Invalid notation length. Expected 2 characters.", nameof(notation));

            char fileLetter = notation[0];
            char rankChar = notation[1];

            if (fileLetter < 'a' || fileLetter > 'h')
                throw new ArgumentException("Invalid file letter. Expected a-h.", nameof(notation));

            if (rankChar < '1' || rankChar > '8')
                throw new ArgumentException("Invalid rank number. Expected 1-8.", nameof(notation));

            return new ChessCoordinate(fileLetter - 'a', rankChar - '1');
        }

        /// <summary>
        /// Creates a ChessCoordinate from zero-based rank and file indices. Rank should be 0-7 (where 0 is the first rank) and file should be 0-7 (where 0 is the 'a' file).
        /// </summary>
        /// <param name="rank"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static ChessCoordinate FromCoordinates(int rank, int file)
        {
            if (file < 0 || file > 7)
                throw new ArgumentException("Invalid file index. Expected 0-7.", nameof(file));

            if (rank < 0 || rank > 7)
                throw new ArgumentException("Invalid rank index. Expected 0-7.", nameof(rank));

            return new ChessCoordinate(file, rank);
        }

        /// <summary>
        /// Converts the ChessCoordinate to standard algebraic notation (e.g., "e4", "a1", "h8").
        /// </summary>
        /// <returns>The algebraic notation string.</returns>
        public string ToNotation()
        {
            char fileLetter = (char)('a' + File);
            return $"{fileLetter}{Rank + 1}";
        }

        /// <summary>
        /// Overrides the default ToString() method to return the algebraic notation of the coordinate.
        /// </summary>
        /// <returns>The algebraic notation string.</returns>
        public override string ToString() => ToNotation();
    }
}