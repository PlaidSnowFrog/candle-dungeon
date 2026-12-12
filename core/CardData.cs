using Godot;

namespace CandleDungeon
{
	[GlobalClass]
	public partial class CardData : Resource
	{
		[Export]
		public string Id { get; set; }

		[Export]
		public string Name { get; set; }

		[Export]
		public string Description { get; set; }

		[Export]
		public Texture2D Art { get; set; }

		[Export]
		public CardEffect[] Effects { get; set; }
	}
}
