using Godot;

namespace candle_dungeon
{

  [GlobalClass]
  public partial class Candle : RefCounted
  {
    [Export]
    public bool isFake { get; set; }

    [Export]
    public bool isLit { get; set; }
  }
}