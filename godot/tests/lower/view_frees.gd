class_name Coin
extends SimulatedIdentity

# A node of the match's freed by code that runs on this machine alone, which the match shows again in the next frame

signal ended(who: Coin)
var hp := 3
var rival: Coin
var crate: PackedScene
var _ghost: Coin
var _spark: Node3D


func _ready() -> void:
	Simulated.on(tick, _step)
	Simulated.local(ended, _ends)
	Simulated.view_call(_flash)


func _step(_delta: float) -> void:
	hp -= 1
	Simulated.view(func(): queue_free())
	Simulated.view(func():
		_spark.queue_free()
		rival.queue_free())
	Simulated.view_verified(func():
		var one := crate.instantiate() as Coin
		add_child(one))
	_flash(rival)
	if hp < 0:
		queue_free()


func _process(_delta: float) -> void:
	if hp <= 0:
		queue_free()
		self.queue_free()
	rival.free()
	rival.rival.queue_free()
	for coin: Coin in [rival]:
		coin.queue_free()
	_spark.queue_free()
	# One this machine made for itself, to show where it would go, is its own
	_ghost.queue_free()
	var shown := crate.instantiate() as Coin
	shown.queue_free()
	_clear(shown)


func _clear(which: Coin) -> void:
	which.queue_free()


func _ends(who: Coin) -> void:
	who.queue_free()


func _flash(target: Coin) -> void:
	target.queue_free()
