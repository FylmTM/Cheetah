class_name Avatar
extends SimulatedIdentity

signal grabbed(at: TrackedTransform)

var kept: TrackedTransform
var at := Vector3.ZERO


func _ready() -> void:
	Simulated.on(tick, _follow)


func _follow(_delta: float, rig: Rig) -> void:
	at = rig.head.origin
	var hand := rig.hand
	hand.position = Vector3.ZERO
	hand = TrackedTransform.new(rig.yaw)
	Simulated.precision(at, 0.01)
