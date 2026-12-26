class_name Rig
extends SimulatedInput

var head := TrackedTransform.new()
var left_hand: TrackedTransform
var right_hand := TrackedTransform.new(Vector3(0.2, 1.0, -0.3))
var left_foot := TrackedTransform.new()
var move := Vector2.ZERO


func _init() -> void:
	Simulated.precision(left_foot, 0.01)
	Simulated.precision(right_hand, 0.001)
	Simulated.dont_extrapolate(left_foot)
