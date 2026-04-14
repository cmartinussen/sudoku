using SudokuMaui.Game;

namespace SudokuMaui;

public partial class MainPage : ContentPage
{
	private readonly SudokuSession _session = new();
	private readonly Entry[,] _cells = new Entry[9, 9];
	private bool _isUpdating;
	private bool _isInitializing = true;
	private Entry? _selectedEntry;

	public MainPage()
	{
		InitializeComponent();
		BuildGrid();
		DifficultyPicker.ItemsSource = Enum.GetNames(typeof(SudokuDifficulty));
		DifficultyPicker.SelectedIndex = 0;
		StartNewGame();
		_isInitializing = false;
	}

	private void BuildGrid()
	{
		SudokuGrid.RowDefinitions.Clear();
		SudokuGrid.ColumnDefinitions.Clear();
		SudokuGrid.Children.Clear();

		for (var i = 0; i < 9; i++)
		{
			SudokuGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			SudokuGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
		}

		for (var row = 0; row < 9; row++)
		{
			for (var col = 0; col < 9; col++)
			{
				var entry = new Entry
				{
					HorizontalTextAlignment = TextAlignment.Center,
					VerticalTextAlignment = TextAlignment.Center,
					Keyboard = Keyboard.Numeric,
					MaxLength = 1,
					FontSize = 22,
					FontAutoScalingEnabled = false,
					MinimumHeightRequest = 0,
					MinimumWidthRequest = 0,
					HorizontalOptions = LayoutOptions.Fill,
					VerticalOptions = LayoutOptions.Fill,
					Margin = new Thickness(0),
					BackgroundColor = (row / 3 + col / 3) % 2 == 0 ? Color.FromArgb("#F5F5F5") : Color.FromArgb("#E9EEF5")
				};

				entry.BindingContext = new CellPosition(row, col);
				entry.TextChanged += OnCellTextChanged;
				entry.Focused += OnCellFocused;

				var border = new Border
				{
					Stroke = Color.FromArgb("#2C3E50"),
					StrokeThickness = 0.5,
					Padding = new Thickness(0),
					Content = entry
				};

				if (row % 3 == 0)
				{
					border.Margin = new Thickness(border.Margin.Left, border.Margin.Top + 1.3, border.Margin.Right, border.Margin.Bottom);
				}

				if (col % 3 == 0)
				{
					border.Margin = new Thickness(border.Margin.Left + 1.3, border.Margin.Top, border.Margin.Right, border.Margin.Bottom);
				}

				border.SetValue(Grid.RowProperty, row);
				border.SetValue(Grid.ColumnProperty, col);
				SudokuGrid.Children.Add(border);
				_cells[row, col] = entry;
			}
		}
	}

	private void StartNewGame()
	{
		var difficulty = GetSelectedDifficulty();
		_session.NewGame(difficulty);
		RenderBoard();
		StatusLabel.Text = $"{difficulty} puzzle ready.";
	}

	private SudokuDifficulty GetSelectedDifficulty()
	{
		if (DifficultyPicker.SelectedItem is string selected && Enum.TryParse<SudokuDifficulty>(selected, out var parsed))
		{
			return parsed;
		}

		return SudokuDifficulty.Easy;
	}

	private void RenderBoard()
	{
		_isUpdating = true;

		for (var row = 0; row < 9; row++)
		{
			for (var col = 0; col < 9; col++)
			{
				var cell = _cells[row, col];
				var value = _session.PlayerGrid[row, col];
				var isGiven = _session.IsGivenCell(row, col);

				cell.Text = value == 0 ? string.Empty : value.ToString();
				cell.IsReadOnly = isGiven;
				cell.TextColor = isGiven ? Color.FromArgb("#1F2937") : Color.FromArgb("#0B5FFF");
				cell.FontAttributes = isGiven ? FontAttributes.Bold : FontAttributes.None;
			}
		}

		_isUpdating = false;
	}

	private void OnCellFocused(object? sender, FocusEventArgs e)
	{
		_selectedEntry = sender as Entry;
	}

	private void OnCellTextChanged(object? sender, TextChangedEventArgs e)
	{
		if (_isUpdating || sender is not Entry entry || entry.BindingContext is not CellPosition position)
		{
			return;
		}

		var normalized = NormalizeEntry(e.NewTextValue);
		if (!string.Equals(normalized, e.NewTextValue, StringComparison.Ordinal))
		{
			_isUpdating = true;
			entry.Text = normalized;
			_isUpdating = false;
		}

		if (string.IsNullOrWhiteSpace(normalized))
		{
			_session.ClearCell(position.Row, position.Col);
			StatusLabel.Text = "Cell cleared.";
			return;
		}

		var value = normalized[0] - '0';
		if (!_session.TrySetCell(position.Row, position.Col, value, out var error))
		{
			_isUpdating = true;
			entry.Text = string.Empty;
			_isUpdating = false;
			StatusLabel.Text = error;
			return;
		}

		if (_session.IsSolved())
		{
			StatusLabel.Text = "Great job. Puzzle solved!";
			return;
		}

		StatusLabel.Text = "Move accepted.";
	}

	private static string NormalizeEntry(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return string.Empty;
		}

		var ch = raw.Trim().Last();
		return ch is >= '1' and <= '9' ? ch.ToString() : string.Empty;
	}

	private void OnDifficultyChanged(object? sender, EventArgs e)
	{
		if (_isInitializing)
		{
			return;
		}

		StartNewGame();
	}

	private void OnNewGameClicked(object? sender, EventArgs e)
	{
		StartNewGame();
	}

	private void OnClearSelectedClicked(object? sender, EventArgs e)
	{
		if (_selectedEntry?.BindingContext is not CellPosition position)
		{
			StatusLabel.Text = "Select a cell first.";
			return;
		}

		if (_session.IsGivenCell(position.Row, position.Col))
		{
			StatusLabel.Text = "Given cells cannot be edited.";
			return;
		}

		_session.ClearCell(position.Row, position.Col);
		_isUpdating = true;
		_selectedEntry.Text = string.Empty;
		_isUpdating = false;
		StatusLabel.Text = "Selected cell cleared.";
	}

	private void OnCheckClicked(object? sender, EventArgs e)
	{
		if (_session.IsSolved())
		{
			StatusLabel.Text = "Puzzle complete. Well done!";
		}
		else
		{
			StatusLabel.Text = "Not solved yet. Keep going.";
		}
	}

	private readonly record struct CellPosition(int Row, int Col);
}
