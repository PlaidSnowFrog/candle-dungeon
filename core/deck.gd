extends GridContainer

@export var cards: Array[CardData]


# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	_build_grid()


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(_delta: float) -> void:
	pass


# why in the fuckity fuck is this not showing as a gui on its own
func _build_grid() -> void:
	for card in cards:
		var b := Button.new()
		b.text = card.name
		b.pressed.connect(_play_card.bind(card))
		add_child(b)

func _play_card(card: CardData) -> void:
	var game := get_parent() as Game
	for effect in card.effects:
		effect.apply(game.get_candle_grid())
	game.refresh_candles()
	
	# remove card
	cards.pop_at(cards.find(card))
	for child in get_children():
		if child is Button and child.text == card.name:
			remove_child(child)
			child.queue_free()
			break
