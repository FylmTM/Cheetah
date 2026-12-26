class_name HelpersProblems
extends SimulatedIdentity

@onready var _label: Label = $Label
@onready var _button: Button = $Button

var gold := 0


func _ready() -> void:
	Simulated.on(tick, _step)
	Simulated.command(buy).with_ownership()
	_button.pressed.connect(refill)
	_button.pressed.connect(func(): refill())
	_button.pressed.connect(buy.bind(3))


func _step(_delta: float) -> void:
	flash()
	shows()
	gain()
	gold += count()
	Simulated.view(func(): refill())
	_show_gold()


func buy(price: int) -> void:
	gold -= price


# This machine's: nothing is said here, but where the match calls it
func flash() -> void:
	_label.modulate = Color.RED


# This machine's through `flash`
func shows() -> void:
	flash()


func count() -> int:
	return _label.text.length()


# The match's, so its call of `flash` is what is wrong
func gain() -> void:
	gold += 1
	flash()


# The match's: nothing is said here, but where this machine's code calls it
func refill() -> void:
	gold = 100


# The match's through `refill`
func refills() -> void:
	refill()


# Both, and called by nothing
func mixed() -> void:
	gold += 1
	_label.text = str(gold)


func mixed_too() -> void:
	$Panel.visible = true
	refills()


func _show_gold() -> void:
	_label.text = str(gold)


func _process(_delta: float) -> void:
	refills()


func _exit_tree() -> void:
	gold = 0


# This machine's, and hands on a function of the match's
func fades() -> void:
	create_tween().tween_callback(refill)
