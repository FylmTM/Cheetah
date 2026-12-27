extends Node

@export var player: Player


func _ready() -> void:
	$Button.pressed.connect(player.refill)


func _process(_delta: float) -> void:
	$Label.text = str(player.worth())
	player.flash()
	player.refill()


# The match's player freed here comes back; one made here to show a hat on is this script's
func _on_quit() -> void:
	player.queue_free()
	var shown := load("res://player.tscn").instantiate() as Player
	add_child(shown)
	shown.queue_free()
	queue_free()


# This script's own, no simulated node's
func refill() -> void:
	pass


func _exit_tree() -> void:
	refill()
