extends Node

@export var player: Player


func _ready() -> void:
	$Button.pressed.connect(player.refill)


func _process(_delta: float) -> void:
	$Label.text = str(player.worth())
	player.flash()
	player.refill()


# This script's own, no simulated node's
func refill() -> void:
	pass


func _exit_tree() -> void:
	refill()
