class_name CandleGrid
extends RefCounted

@export var width: int

@export var height: int

var cells: Array = []

var fake_pos: Vector2i


static func generate(w: int, h: int, rng: RandomNumberGenerator, fill := 1.0) -> CandleGrid:
	var grid := CandleGrid.new()
	grid.width = w
	grid.height = h
	grid.cells.resize(w)
	for x in w:
		var column := []
		column.resize(h)
		grid.cells[x] = column
	var spots: Array[Vector2i] = []

	for y in h:
		for x in w:
			if rng.randf() < fill:
				grid.cells[x][y] = Candle.new()
				spots.append(Vector2i(x, y))

	grid.fake_pos = spots[rng.randi_range(0, spots.size() - 1)]
	grid.cells[grid.fake_pos.x][grid.fake_pos.y].is_fake = true

	return grid
