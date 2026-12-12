using CandleDungeon;
using Godot;
using System;

public partial class Deck : GridContainer
{
	[Export]
	public CardData[] Cards { get; set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		BuildGrid();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	private void BuildGrid() {
		foreach (CardData Card in Cards) {
			Button b = new Button();
			b.Text = Card.Name;

			AddChild(b);
		}
	}
}
