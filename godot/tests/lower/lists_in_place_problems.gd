class_name ListsInPlaceProblems
extends SimulatedIdentity
# What Godot never finds in a list, and `in range(...)` as it can't be asked

enum Mood { WANDER, CHASE }

const LEVELS: Array[int] = [1, 2]

var hp := 3
var speed := 1.5
var mood := Mood.CHASE
var place := Vector3.ZERO
var levels: Array[int] = []


func _ready() -> void:
	Simulated.on(tick, _step)


func _step(_delta: float) -> void:
	if speed in [1.5, 2]:
		hp = 1
	if speed in [-1]:
		hp = 1
	if hp in [1, 2.0]:
		hp = 1
	if hp in [1, 2.5]:
		hp = 1
	if speed in [0.5, hp]:
		hp = 1
	if mood in [0.5]:
		hp = 1
	if hp + 1 in [1.0]:
		hp = 1
	if hp in ["one"]:
		hp = 1
	if place in [Vector3i.ZERO]:
		hp = 1
	if [1, 2].has(speed):
		hp = 1
	if speed in LEVELS or levels.has(speed):
		hp = 1
	if hp in []:
		hp = 1
	if hp in {}:
		hp = 1
	if speed in range(1, 5):
		hp = 1
	if hp in range():
		hp = 1
	if hp in range(1, 5, 0):
		hp = 1
