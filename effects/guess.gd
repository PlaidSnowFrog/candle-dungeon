class_name LightRandomEffect
extends CardEffect


func apply(grid: CandleGrid) -> void:
	var rng := RandomNumberGenerator.new()
	rng.randomize()

	# collect every candle that isn't lit yet
	var unlit: Array[Candle] = []
	for column in grid.cells:
		for candle: Candle in column:
			if candle != null and not candle.is_lit:
				unlit.append(candle)

	if unlit.is_empty():
		return

	unlit[rng.randi_range(0, unlit.size() - 1)].is_lit = true
