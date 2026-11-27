namespace ConnectFour.Models;

public enum PieceColor { None, Red, Yellow }

public enum GameStatus { InProgress, Won, Draw }

public record Move(int Number, PieceColor Player, int Row, int Column);

public class GameBoard
{
    public const int Rows = 6;
    public const int Columns = 7;

    private readonly PieceColor[,] _cells = new PieceColor[Rows, Columns];
    private readonly List<Move> _moves = new();

    public PieceColor CurrentPlayer { get; private set; } = PieceColor.Red;
    public GameStatus Status { get; private set; } = GameStatus.InProgress;
    public PieceColor Winner { get; private set; } = PieceColor.None;
    public IReadOnlyList<Move> Moves => _moves;
    public HashSet<(int Row, int Col)> WinningCells { get; } = new();

    public PieceColor this[int row, int col] => _cells[row, col];

    public bool IsColumnFull(int col) => _cells[0, col] != PieceColor.None;

    public bool CanPlay(int col) => Status == GameStatus.InProgress && !IsColumnFull(col);

    public bool Drop(int col)
    {
        if (!CanPlay(col)) return false;

        int row = Rows - 1;
        while (_cells[row, col] != PieceColor.None) row--;

        _cells[row, col] = CurrentPlayer;
        _moves.Add(new Move(_moves.Count + 1, CurrentPlayer, row, col));

        if (CheckWin(row, col))
        {
            Status = GameStatus.Won;
            Winner = CurrentPlayer;
        }
        else if (_moves.Count == Rows * Columns)
        {
            Status = GameStatus.Draw;
        }
        else
        {
            CurrentPlayer = CurrentPlayer == PieceColor.Red ? PieceColor.Yellow : PieceColor.Red;
        }
        return true;
    }

    public void Reset()
    {
        Array.Clear(_cells);
        _moves.Clear();
        WinningCells.Clear();
        CurrentPlayer = PieceColor.Red;
        Status = GameStatus.InProgress;
        Winner = PieceColor.None;
    }

    private bool CheckWin(int row, int col)
    {
        var color = _cells[row, col];
        (int dr, int dc)[] directions = { (0, 1), (1, 0), (1, 1), (1, -1) };

        foreach (var (dr, dc) in directions)
        {
            var line = new List<(int, int)> { (row, col) };
            Collect(row, col, dr, dc, color, line);
            Collect(row, col, -dr, -dc, color, line);
            if (line.Count >= 4)
            {
                foreach (var cell in line) WinningCells.Add(cell);
                return true;
            }
        }
        return false;
    }

    private void Collect(int row, int col, int dr, int dc, PieceColor color, List<(int, int)> line)
    {
        int r = row + dr, c = col + dc;
        while (r >= 0 && r < Rows && c >= 0 && c < Columns && _cells[r, c] == color)
        {
            line.Add((r, c));
            r += dr;
            c += dc;
        }
    }
}
