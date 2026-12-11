using Godot;

namespace CandleDungeon
{
  [GlobalClass]
  public partial class CandleGrid : RefCounted
  {
    [Export]
    public int Width { get; set; }

    [Export]
    public int Height { get; set; }

    public Candle[,] Cells { get; set; }
    public Vector2I FakePos;

    public static CandleGrid Generate(int w, int h, RandomNumberGenerator rng, float fill = 1)
    {
      var grid = new CandleGrid { Width = w, Height = h, Cells = new Candle[w, h] };
      var spots = new System.Collections.Generic.List<Vector2I>();

      for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
          if (rng.Randf() < fill)
          {
            grid.Cells[x, y] = new Candle();
            spots.Add(new Vector2I(x, y));
          }
        }

      grid.FakePos = spots[rng.RandiRange(0, spots.Count - 1)];
      grid.Cells[grid.FakePos.X, grid.FakePos.Y].IsFake = true;
      
      return grid;
    }

  }
}