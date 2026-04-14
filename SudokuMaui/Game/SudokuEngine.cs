namespace SudokuMaui.Game;

public enum SudokuDifficulty
{
	Easy,
	Medium,
	Hard
}

public sealed class SudokuSession
{
	private int[,] _solution = new int[9, 9];
	private bool[,] _given = new bool[9, 9];

	public int[,] PlayerGrid { get; private set; } = new int[9, 9];

	public void NewGame(SudokuDifficulty difficulty)
	{
		var puzzle = SudokuGenerator.GeneratePuzzle(difficulty);
		_solution = puzzle.Solution;
		_given = puzzle.Given;
		PlayerGrid = puzzle.Puzzle;
	}

	public bool IsGivenCell(int row, int col)
	{
		return _given[row, col];
	}

	public bool TrySetCell(int row, int col, int value, out string error)
	{
		error = string.Empty;

		if (_given[row, col])
		{
			error = "Given cells cannot be changed.";
			return false;
		}

		if (value is < 1 or > 9)
		{
			error = "Only numbers 1 to 9 are allowed.";
			return false;
		}

		if (!SudokuRules.IsValidMove(PlayerGrid, row, col, value))
		{
			error = "That move breaks Sudoku row, column, or box rules.";
			return false;
		}

		PlayerGrid[row, col] = value;
		return true;
	}

	public void ClearCell(int row, int col)
	{
		if (!_given[row, col])
		{
			PlayerGrid[row, col] = 0;
		}
	}

	public bool IsSolved()
	{
		for (var row = 0; row < 9; row++)
		{
			for (var col = 0; col < 9; col++)
			{
				if (PlayerGrid[row, col] == 0 || PlayerGrid[row, col] != _solution[row, col])
				{
					return false;
				}
			}
		}

		return true;
	}
}

public static class SudokuRules
{
	public static bool IsValidMove(int[,] grid, int row, int col, int value)
	{
		for (var c = 0; c < 9; c++)
		{
			if (c != col && grid[row, c] == value)
			{
				return false;
			}
		}

		for (var r = 0; r < 9; r++)
		{
			if (r != row && grid[r, col] == value)
			{
				return false;
			}
		}

		var boxStartRow = row / 3 * 3;
		var boxStartCol = col / 3 * 3;
		for (var r = boxStartRow; r < boxStartRow + 3; r++)
		{
			for (var c = boxStartCol; c < boxStartCol + 3; c++)
			{
				if ((r != row || c != col) && grid[r, c] == value)
				{
					return false;
				}
			}
		}

		return true;
	}
}

public static class SudokuGenerator
{
	private static readonly Random Rng = new();

	public static SudokuPuzzle GeneratePuzzle(SudokuDifficulty difficulty)
	{
		var solved = new int[9, 9];
		FillSolvedGrid(solved, 0, 0);

		var puzzle = (int[,])solved.Clone();
		var given = new bool[9, 9];

		var targetClues = difficulty switch
		{
			SudokuDifficulty.Easy => 40,
			SudokuDifficulty.Medium => 32,
			_ => 26
		};

		var cells = new List<(int Row, int Col)>();
		for (var row = 0; row < 9; row++)
		{
			for (var col = 0; col < 9; col++)
			{
				cells.Add((row, col));
			}
		}

		Shuffle(cells);
		var clueCount = 81;

		foreach (var (row, col) in cells)
		{
			if (clueCount <= targetClues)
			{
				break;
			}

			var backup = puzzle[row, col];
			puzzle[row, col] = 0;

			var candidate = (int[,])puzzle.Clone();
			if (CountSolutions(candidate, 2) != 1)
			{
				puzzle[row, col] = backup;
				continue;
			}

			clueCount--;
		}

		for (var row = 0; row < 9; row++)
		{
			for (var col = 0; col < 9; col++)
			{
				given[row, col] = puzzle[row, col] != 0;
			}
		}

		return new SudokuPuzzle((int[,])puzzle.Clone(), solved, given);
	}

	private static bool FillSolvedGrid(int[,] grid, int row, int col)
	{
		if (row == 9)
		{
			return true;
		}

		var nextRow = col == 8 ? row + 1 : row;
		var nextCol = col == 8 ? 0 : col + 1;
		var values = Enumerable.Range(1, 9).ToList();
		Shuffle(values);

		foreach (var value in values)
		{
			if (!SudokuRules.IsValidMove(grid, row, col, value))
			{
				continue;
			}

			grid[row, col] = value;
			if (FillSolvedGrid(grid, nextRow, nextCol))
			{
				return true;
			}
			grid[row, col] = 0;
		}

		return false;
	}

	private static int CountSolutions(int[,] grid, int stopAfter)
	{
		var empty = FindEmpty(grid);
		if (empty is null)
		{
			return 1;
		}

		var row = empty.Value.Row;
		var col = empty.Value.Col;
		var count = 0;

		for (var value = 1; value <= 9; value++)
		{
			if (!SudokuRules.IsValidMove(grid, row, col, value))
			{
				continue;
			}

			grid[row, col] = value;
			count += CountSolutions(grid, stopAfter);
			if (count >= stopAfter)
			{
				grid[row, col] = 0;
				return count;
			}
			grid[row, col] = 0;
		}

		return count;
	}

	private static (int Row, int Col)? FindEmpty(int[,] grid)
	{
		for (var row = 0; row < 9; row++)
		{
			for (var col = 0; col < 9; col++)
			{
				if (grid[row, col] == 0)
				{
					return (row, col);
				}
			}
		}

		return null;
	}

	private static void Shuffle<T>(IList<T> list)
	{
		for (var i = list.Count - 1; i > 0; i--)
		{
			var j = Rng.Next(i + 1);
			(list[i], list[j]) = (list[j], list[i]);
		}
	}
}

public sealed record SudokuPuzzle(int[,] Puzzle, int[,] Solution, bool[,] Given);
