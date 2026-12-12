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
	private GridContainer _grid;
	private RandomNumberGenerator _rng = new RandomNumberGenerator();


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_grid = GetNode<GridContainer>("Grid");

		_rng.Randomize();
		_candle_grid = CandleGrid.Generate(_grid_w, _grid_h, _rng);

		_grid.Columns = _candle_grid.Width;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
