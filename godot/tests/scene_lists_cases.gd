## A list of scenes set in the Inspector (`@export var waves: Array[PackedScene]`) as the build reads it of a node and the
## lowering writes it: each scene's number at its index, and the scenes ones code can instantiate, named nowhere else.
## Run by purr_godot_lower.
extends SceneTree

const MOB := "class_name CaseMob\nextends SimulatedIdentity\n\n@export var hp := 1\n"
const WAVES := "class_name CaseWaves\nextends SimulatedIdentity\n\n@export var waves: Array[PackedScene]\nvar made := 0\n\nfunc _ready() -> void:\n\tSimulated.on(tick, _step)\n\n" \
	+ "func _step(_delta: float) -> void:\n\tif made < waves.size() and waves[made] != null:\n\t\tvar mob := waves[made].instantiate() as CaseMob\n\t\tadd_sibling(mob)\n\tmade += 1\n"

var failed := 0
var cases := 0
var scripts := []


func _initialize() -> void:
	var mob := _script("case_mob", MOB)
	var waves := _script("case_waves", WAVES)
	var weak := _mob(mob, "weak", 10)
	var strong := _mob(mob, "strong", 20)
	_case("each scene by its number, one twice, and an empty slot in its place", waves, [weak, null, strong, weak],
		["waves = [0, -1, 1, 0]", "return CaseMob { hp = 10 };", "return CaseMob { hp = 20 };"])
	_case("no scene in it, which nothing can come of", waves, [], ["waves = []"], "PGD0063 No scene has a CaseMob root.")
	print("%d of %d lists of scenes as they should be" % [cases - failed, cases])
	quit(1 if failed > 0 else 0)


func _script(file: String, text: String) -> Script:
	var path := "res://tests/%s.gd" % file
	var f := FileAccess.open(path, FileAccess.WRITE)
	f.store_string(text)
	f.close()
	scripts.append({"path": path, "text": text})
	# Godot knows no class made here by its name: the node's file has the field alone
	var alone := GDScript.new()
	alone.source_code = "extends SimulatedIdentity\n" + "\n".join(Array(text.split("\n")).filter(func(l: String) -> bool: return l.begins_with("@export")))
	alone.reload()
	alone.take_over_path(path)
	return alone


func _mob(script: Script, name: String, hp: int) -> PackedScene:
	var node := Node3D.new()
	node.name = name.to_pascal_case()
	node.set_script(script)
	node.set("hp", hp)
	var packed := PackedScene.new()
	packed.pack(node)
	packed.take_over_path("res://tests/case_%s.tscn" % name)
	node.free()
	return packed


# The Purr of a scene with a node of `script` that has `list`, which must have the lines `want`; `problem`: the one it says
func _case(name: String, script: Script, list: Array, want: Array, problem := "") -> void:
	cases += 1
	var root := Node3D.new()
	var node := Node3D.new()
	node.name = "Waves"
	node.set_script(script)
	node.set("waves", Array(list, TYPE_OBJECT, &"PackedScene", null))
	root.add_child(node)
	var scene := []
	var build := PurrBuild.new()
	var simulated := {}
	for s: Dictionary in scripts:
		simulated[s.path] = true
	build._walk(root, root, simulated, scene)
	var lower := PurrLower.new()
	lower.scene_reader = func(path: String) -> Dictionary: return build._scene_root(path, simulated)
	lower.lower(scripts, scene, {}, "Test")
	root.free()
	var said := (build.diagnostics + lower.errors + lower.warnings).map(func(e: Dictionary) -> String: return "%s %s" % [e.code, e.message])
	var wrong := PackedStringArray()
	if said.size() != (0 if problem == "" else 1) or problem != "" and not said[0].begins_with(problem):
		wrong.append("wanted %s, and got %s" % ["no problem" if problem == "" else "`%s`" % problem, said])
	for w: String in want:
		if not w in lower.text:
			wrong.append("the Purr has no `%s`" % w)
	if wrong.is_empty():
		print("ok   %s" % name)
		return
	failed += 1
	printerr("FAIL %s:\n    %s\n%s" % [name, "\n    ".join(wrong), lower.text])
