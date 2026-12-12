using Godot;

namespace CandleDungeon
{
  [GlobalClass]
  public partial class LightRandomEffect : CardEffect
  {
    public override void Apply(CandleGrid Grid)
    {
      var rng = new RandomNumberGenerator();
      rng.Randomize();

      // collect every candle that isn't lit yet
      var unlit = new System.Collections.Generic.List<Candle>();
      foreach (Candle candle in Grid.Cells)
      {
        if (candle != null && !candle.IsLit)
          unlit.Add(candle);
      }

      if (unlit.Count == 0)
        return;

      unlit[rng.RandiRange(0, unlit.Count - 1)].IsLit = true;
    }
  }
}