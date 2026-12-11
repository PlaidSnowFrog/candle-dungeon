using Godot;

[GlobalClass]
public partial class Candle : RefCounted
{
  [Export]
  public bool isFake { get; set; }
  
  [Export]
  public bool isLit { get; set; }
}