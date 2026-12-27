class_name ResourceProblems
extends SimulatedIdentity

@export var item: ItemData
@export var items: Array[ItemData] = []
var curve: Curve
var by_name: Dictionary[String, ItemData] = {}
var label: Label
var kind: ItemData.Kind
var _kept: ItemData
@export var damage := 3


func _ready() -> void:
	Simulated.on(tick, _step)


func _step(_delta: float) -> void:
	damage += 1
