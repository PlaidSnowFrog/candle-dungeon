using Godot;

namespace candle_dungeon
{
	[GlobalClass]
	public partial class CardData : Resource
	{
		[Export]
		public string id { get; set; }

		[Export]
		public string name { get; set; }

		[Export]
		public string description { get; set; }

		[Export]
		public Texture2D art { get; set; }

		[Export]
		public CardEffect[] effects { get; set; }
	}
}