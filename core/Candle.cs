using Godot;

namespace CandleDungeon
{

  [GlobalClass]
  public partial class Candle : RefCounted
  {
    [Export]
    public bool IsFake { get; set; }

    [Export]
    public bool IsLit { get; set; }
  }
}