using Godot;

[GlobalClass]
public partial class CandleGrid : RefCounted
{
  [Export]
  public int width { get; set; }

  [Export]
  public int height { get; set; }
}