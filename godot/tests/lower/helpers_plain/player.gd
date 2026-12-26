class_name Player
extends SimulatedIdentity

var gold := 0
var other: Player


func _ready() -> void:
	Simulated.on(tick, _step)


func _step(_delta: float) -> void:
	if other != null:
		other.refill()
		other.flash()


func refill() -> void:
	gold = 100


func worth() -> int:
	return gold * 2


func flash() -> void:
	$Sprite.modulate = Color.RED
