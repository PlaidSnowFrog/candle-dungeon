using Godot;

namespace candle_dungeon
{
  [GlobalClass]
  public partial class CandleGrid : RefCounted
  {
    [Export]
    public int width { get; set; }

    [Export]
    public int height { get; set; }

    public Candle[,] cells { get; set; }
    public Vector2I fakePos;

    public static CandleGrid Generate(int w, int h, RandomNumberGenerator rng, float fill = 1)
    {
      var grid = new CandleGrid { width = w, height = h, cells = new Candle[w, h] };
      var spots = new System.Collections.Generic.List<Vector2I>();

      for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
          if (rng.Randf() < fill)
          {
            grid.cells[x, y] = new Candle();
            spots.Add(new Vector2I(x, y));
          }
        }

      grid.fakePos = spots[rng.RandiRange(0, spots.Count - 1)];
      grid.cells[grid.fakePos.X, grid.fakePos.Y].isFake = true;
      
      return grid;
    }

  }
}