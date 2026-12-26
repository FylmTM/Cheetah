class_name KeptProblems
extends SimulatedIdentity

var tags: Array[int] = []
var n := 0


func _ready() -> void:
	Simulated.on(tick, _step)


func _step(_delta: float) -> void:
	var twice := func(k: int) -> int: return k * 2
	n = twice(3)
	n = twice.call(1, 2)
	twice.bind(3)
	twice = func(k: int) -> int: return k * 3
	var held := [twice]
	var loose := func(k) -> int: return k
	var later: Callable
	tags.sort_custom(twice)
	Simulated.view(func(): print(twice.call(n)))
	var seen: Array[int] = []
	var note := func(k: int) -> void: seen.append(k)
	seen = [1]
	note.call(2)
	var either := func(k: int):
		if k > 0:
			return 1
		return "none"
	either.call(1)
