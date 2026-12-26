class_name Rig
extends SimulatedInput

var head := TrackedTransform.new()
var hand := TrackedTransform.new()
var yaw := 0.0


func _init() -> void:
	Simulated.precision(head, 0.5)
	Simulated.precision(hand, 0.01)
	Simulated.precision(hand, 0.01)
	Simulated.precision(yaw, 0.01)
	Simulated.precision(head)
