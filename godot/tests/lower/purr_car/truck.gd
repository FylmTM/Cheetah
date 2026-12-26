## A car with a PurrCar under it, which its own code gives the pedals and reads
class_name Truck
extends SimulatedVehicleBody3D

@onready var car: PurrCar = $PurrCar
var fastest := 0.0


func _ready() -> void:
	Simulated.on(tick, _drive)


func _drive(_delta: float) -> void:
	car.throttle = Input.get_axis("ui_down", "ui_up")
	car.steer = Input.get_axis("ui_left", "ui_right")
	car.brake = 1.0 if Input.is_action_pressed("ui_accept") else 0.0
	car.handbrake = Input.is_action_pressed("ui_cancel")
	fastest = maxf(fastest, car.speed)
