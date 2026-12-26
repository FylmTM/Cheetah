## Test-only (purr_godot_csharp_nodeless): a match no node of which is simulated is shown to its scripts.
##   -- reload: the scene's only simulated node is taken out as the match plays, and the match plays on in the new build
##   with nothing: that build from the start
extends SceneTree

const RIG := "res://tests/nodeless/rig.tscn"
const LAMP := "res://tests/nodeless/Lamp.cs"
var reloads := false
var reloaded := -1
var began := -1
var shown := 0


func _initialize() -> void:
	reloads = OS.get_cmdline_user_args().has("reload")
	change_scene_to_file(ProjectSettings.get_setting("application/run/main_scene"))


func _process(_delta: float) -> bool:
	var runner := root.get_node_or_null("Purr") as PurrRunner
	if Time.get_ticks_msec() > 100000:
		return _finish("FAIL: timed out (began=%d, reloaded=%d, shown=%d)" % [began, reloaded, shown])
	if runner == null:
		return false
	if runner.error != "":
		return _finish("FAIL: " + runner.error)
	if runner.packet == null or runner.packet.tick < 10:
		return false
	var tick: int = runner.packet.tick
	if began < 0:
		began = tick
		if _nodes(runner) != (1 if reloads else 0):
			return _finish("FAIL: %d nodes are shown as it begins" % _nodes(runner))
		runner.frame_shown.connect(func(_packet: Object) -> void: shown += 1)
		if reloads:
			runner.logged.connect(func(kind: int, _text: String) -> void:
				if kind == PurrRunner.Log.RELOADED and reloaded < 0:
					reloaded = runner.packet.tick)
			return _take_out()
		return false
	if reloads and reloaded < 0:
		return false
	if tick < (reloaded if reloads else began) + 30:
		return false
	var clocks := runner.find_all("Clock")
	var ticks := PackedInt32Array()
	if clocks.copy_to(ticks, "Ticks") != 1 or ticks[0] < 30 or shown < 1 or _nodes(runner) != 0:
		return _finish("FAIL: clocks %s, %d frames, %d nodes at tick %d" % [ticks, shown, _nodes(runner), tick])
	return _finish("ok: a match with no simulated node plays%s" % (" on after the reload that took its last" if reloads else ""))


func _nodes(runner: PurrRunner) -> int:
	return runner._slot_node.filter(func(node: Variant) -> bool: return node != null).size()


func _take_out() -> bool:
	var scene := FileAccess.open(RIG, FileAccess.WRITE)
	scene.store_string("[gd_scene format=3]\n\n[node name=\"World\" type=\"Node3D\"]\n")
	scene.close()
	DirAccess.remove_absolute(LAMP)
	var build := PurrBuild.new()
	if build.run(true, false):
		return false
	return _finish("FAIL: the build without the node failed:\n%s" % build.output)


func _finish(result: String) -> bool:
	(print if result.begins_with("ok") else printerr).call(result)
	quit(0 if result.begins_with("ok") else 1)
	return true
