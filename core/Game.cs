using CandleDungeon;
using Godot;

public partial class Game : Control
{
	private const int START_W = 3;
	private const int START_H = 3;
	private static readonly Vector2 CELL_SIZE = new Vector2(90, 90);
	private static readonly Color OFF_COLOR = new Color(0.85f, 0.8f, 0.65f);
	private static readonly Color ON_COLOR = Colors.Red;

	private int _grid_w = START_W;
	private int _grid_h = START_H;

	private CandleGrid _candle_grid;
	private RandomNumberGenerator _rng = new RandomNumberGenerator();
	private GridContainer _grid;

	private CardEffect _effect = null;

	public override void _Ready()
	{
		_grid = GetNode<GridContainer>("Grid");
		_rng.Randomize();
		BuildGrid();
	}

	private void BuildGrid()
	{
		// clear the previous level's rectangles
		foreach (Node child in _grid.GetChildren())
		{
			_grid.RemoveChild(child);
			child.QueueFree();
		}

		_candle_grid = CandleGrid.Generate(_grid_w, _grid_h, _rng);
		_grid.Columns = _candle_grid.Width;

		for (int y = 0; y < _candle_grid.Height; y++)
		{
			for (int x = 0; x < _candle_grid.Width; x++)
			{
				Candle candle = _candle_grid.Cells[x, y];

				if (candle == null)
				{
					// empty spot (only when fill < 1): keeps the grid aligned
					_grid.AddChild(new Control { CustomMinimumSize = CELL_SIZE });
					continue;
				}

				var rect = new ColorRect { CustomMinimumSize = CELL_SIZE, Color = OFF_COLOR };
				rect.GuiInput += e => OnCandleInput(e, rect, candle);
				_grid.AddChild(rect);
			}
		}
	}

	private void OnCandleInput(InputEvent e, ColorRect rect, Candle candle)
	{
		if (e is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
		{
			if (_effect != null) {
				GD.Print("Effect is active");
			}


			if (candle.IsFake)
			{
				GetTree().ReloadCurrentScene();   // wrong one: silent restart of the run
				return;
			}

			candle.IsLit = true;
			rect.Color = ON_COLOR;

			if (IsCompleted())
				Callable.From(NextLevel).CallDeferred();
		}
	}

	private bool IsCompleted()
	{
		for (int y = 0; y < _candle_grid.Height; y++)
		{
			for (int x = 0; x < _candle_grid.Width; x++)
			{
				Candle c = _candle_grid.Cells[x, y];
				if (c != null && !c.IsFake && !c.IsLit)
					return false;
			}
		}
		return true;
	}

	private void NextLevel()
	{
		_grid_w++;
		_grid_h++;
		BuildGrid();
	}
}
