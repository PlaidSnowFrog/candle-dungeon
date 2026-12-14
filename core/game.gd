class_name Game
extends Control

const START_W := 3
const START_H := 3
const CELL_SIZE := Vector2(90, 90)
const OFF_COLOR := Color(0.85, 0.8, 0.65)
const ON_COLOR := Color.RED

var _grid_w := START_W
var _grid_h := START_H

var _candle_grid: CandleGrid
var _rng := RandomNumberGenerator.new()
var _grid: GridContainer

var _effect: CardEffect = null


func _ready() -> void:
	_grid = $Grid
	_rng.randomize()
	_build_grid()


func _build_grid() -> void:
	# clear the previous level's rectangles
	for child in _grid.get_children():
		_grid.remove_child(child)
		child.queue_free()

	_candle_grid = CandleGrid.generate(_grid_w, _grid_h, _rng)
	_grid.columns = _candle_grid.width

	for y in _candle_grid.height:
		for x in _candle_grid.width:
			var candle: Candle = _candle_grid.cells[x][y]

			if candle == null:
				# empty spot (only when fill < 1)
				var spacer := Control.new()
				spacer.custom_minimum_size = CELL_SIZE
				_grid.add_child(spacer)
				continue

			var rect := ColorRect.new()
			rect.custom_minimum_size = CELL_SIZE
			rect.color = OFF_COLOR
			rect.gui_input.connect(_on_candle_input.bind(rect, candle))
			_grid.add_child(rect)


func _on_candle_input(e: InputEvent, rect: ColorRect, candle: Candle) -> void:
	if e is InputEventMouseButton and e.pressed and e.button_index == MOUSE_BUTTON_LEFT:
		if _effect != null:
			print("Effect is active")

		if candle.is_fake:
			get_tree().reload_current_scene()
			return

		candle.is_lit = true
		rect.color = ON_COLOR

		if _is_completed():
			_next_level.call_deferred()


func _is_completed() -> bool:
	for y in _candle_grid.height:
		for x in _candle_grid.width:
			var c: Candle = _candle_grid.cells[x][y]
			if c != null and not c.is_fake and not c.is_lit:
				return false
	return true


func _next_level() -> void:
	_grid_w += 1
	_grid_h += 1
	_build_grid()

func get_candle_grid() -> CandleGrid:
	return _candle_grid


func refresh_candles() -> void:
	var i := 0
	for y in _candle_grid.height:
		for x in _candle_grid.width:
			var candle: Candle = _candle_grid.cells[x][y]
			var child := _grid.get_child(i)
			i += 1
			if candle != null and candle.is_lit and child is ColorRect:
				child.color = ON_COLOR

	if _is_completed():
		_next_level.call_deferred()
