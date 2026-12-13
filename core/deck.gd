extends GridContainer

@export var cards: Array[CardData]


# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	_build_grid()


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(_delta: float) -> void:
	pass


func _build_grid() -> void:
	for card in cards:
		var b := Button.new()
		b.text = card.name

		add_child(b)
