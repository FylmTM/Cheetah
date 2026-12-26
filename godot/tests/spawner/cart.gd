## A body the rig's second spawner makes
class_name RigCart
extends SimulatedRigidBody3D

var steps := 0


func _ready() -> void:
	Simulated.on(tick, _step)


func _step(_delta: float) -> void:
	steps += 1
