class_name RectsProblems
extends SimulatedIdentity

var area := Rect2(1, 2, 3, 4)
var room := AABB()
var hit := false


func _ready() -> void:
	Simulated.on(tick, _step)


func _step(_delta: float) -> void:
	hit = room.intersects_ray(Vector3.ZERO, Vector3.UP) != null
	area = Rect2(1, 2, 3)
	hit = area.has_point(Vector3.ZERO)
	hit = area.intersects(room)
	area.colour = 3
	area = area.smaller(2.0)
