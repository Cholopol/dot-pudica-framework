@tool
extends RefCounted

## Syncs the plugin's block into the host .csproj, or removes it when `enable` is false.
static func update(enable: bool, tag: String, block: String) -> void:
	var begin_marker := block.split("\n", false)[0].strip_edges()
	if not begin_marker.begins_with("<!--") or not begin_marker.ends_with("-->") or not begin_marker.contains(":Begin"):
		push_error("%s Host block must start with a <!-- Name:Begin --> marker, got: %s" % [tag, begin_marker])
		return
	var end_marker := begin_marker.replace(":Begin", ":End")

	var csproj_path := _find_host_csproj()
	if csproj_path.is_empty():
		print("%s No host .csproj found under res://, skipping project injection." % tag)
		return
	var content := FileAccess.get_file_as_string(csproj_path)
	if content.is_empty():
		push_error("%s Failed to read %s" % [tag, csproj_path])
		return
	var updated := ""
	if enable:
		updated = _sync_host_block(content, begin_marker, end_marker, block, tag)
	else:
		updated = _remove_host_block(content, begin_marker, end_marker)
	if updated == content:
		return
	var file := FileAccess.open(csproj_path, FileAccess.WRITE)
	if file == null:
		push_error("%s Failed to open %s for writing" % [tag, csproj_path])
		return
	file.store_string(updated)
	file.close()
	print("%s %s host project configuration: %s" % [tag, "Synced" if enable else "Removed", csproj_path])


## True while `plugin` is still listed in the project's enabled plugins.
static func is_still_enabled(plugin: EditorPlugin) -> bool:
	var enabled: PackedStringArray = ProjectSettings.get_setting("editor_plugins/enabled", PackedStringArray())
	var script := plugin.get_script() as Script
	if script == null:
		return false
	var plugin_path: String = script.resource_path.get_base_dir().path_join("plugin.cfg")
	for entry in enabled:
		if str(entry).replace("\\", "/") == plugin_path.replace("\\", "/"):
			return true
	return false


## Warns about every plugin in `required` that is missing from the project's enabled plugin list.
static func require_plugins(tag: String, required: Array) -> void:
	var enabled: PackedStringArray = ProjectSettings.get_setting("editor_plugins/enabled", PackedStringArray())
	var present := {}
	for entry in enabled:
		present[str(entry).replace("\\", "/")] = true
	for entry in required:
		var path := str(entry[0]).replace("\\", "/")
		if not present.has(path):
			push_error("%s Requires %s. Enable %s first." % [tag, str(entry[1]), path])


## Drops a .gdignore into a pure .NET test project so Godot stops importing it and stops writing C# .uid files into it.
static func ignore_tests_dir(tests_dir: String) -> void:
	var absolute := ProjectSettings.globalize_path(tests_dir)
	if not DirAccess.dir_exists_absolute(absolute):
		return
	var ignore_path := absolute.path_join(".gdignore")
	if FileAccess.file_exists(ignore_path):
		return
	var file := FileAccess.open(ignore_path, FileAccess.WRITE)
	if file == null:
		return
	file.store_string("# Ignore pure .NET unit tests from Godot import / C# UID generation.\n")
	file.close()


## Registers a project setting with the given default and editor property hint.
static func ensure_setting(setting_name: String, default_value, type: int, hint: int, hint_string: String) -> void:
	if not ProjectSettings.has_setting(setting_name):
		ProjectSettings.set_setting(setting_name, default_value)
	ProjectSettings.set_as_basic(setting_name, true)
	ProjectSettings.add_property_info({
		"name": setting_name,
		"type": type,
		"hint": hint,
		"hint_string": hint_string
	})


## `ensure_setting` for a file path: TYPE_STRING with PROPERTY_HINT_FILE and the given filter.
static func ensure_path_setting(setting_name: String, default_path: String, filter: String) -> void:
	ensure_setting(setting_name, default_path, TYPE_STRING, PROPERTY_HINT_FILE, filter)


static func _find_host_csproj() -> String:
	var root := ProjectSettings.globalize_path("res://")
	var assembly := str(ProjectSettings.get_setting("dotnet/project/assembly_name", ""))
	if not assembly.is_empty():
		var named := root.path_join("%s.csproj" % assembly)
		if FileAccess.file_exists(named) and not _is_addon_csproj(named):
			return named
	var at_root := _collect_csproj(root, false)
	if at_root.size() > 0:
		return at_root[0]
	var nested := _collect_csproj(root, true)
	if nested.size() > 0:
		return nested[0]
	return ""


static func _collect_csproj(path: String, recursive: bool) -> PackedStringArray:
	var results := PackedStringArray()
	var dir := DirAccess.open(path)
	if dir == null:
		return results
	dir.list_dir_begin()
	while true:
		var entry := dir.get_next()
		if entry.is_empty():
			break
		if dir.current_is_dir():
			if recursive and not entry.begins_with(".") and entry != "addons":
				results.append_array(_collect_csproj(path.path_join(entry), true))
			continue
		if entry.get_extension().to_lower() != "csproj":
			continue
		var full := path.path_join(entry)
		if not _is_addon_csproj(full):
			results.append(full)
	dir.list_dir_end()
	return results


static func _is_addon_csproj(path: String) -> bool:
	return path.replace("\\", "/").to_lower().contains("/addons/")


static func _sync_host_block(content: String, begin_marker: String, end_marker: String, block: String, tag: String) -> String:
	var begin_index := content.find(begin_marker)
	if begin_index == -1:
		return _inject_host_block(content, block, tag)
	var end_index := content.find(end_marker, begin_index)
	if end_index == -1:
		push_error("%s Invalid injected block: missing end marker" % tag)
		return content
	end_index += end_marker.length()
	while end_index < content.length() and (content[end_index] == "\n" or content[end_index] == "\r"):
		end_index += 1
	var existing := content.substr(begin_index, end_index - begin_index)
	if existing.replace("\r\n", "\n").strip_edges() == block.replace("\r\n", "\n").strip_edges():
		return content
	var prefix := _trim_right_whitespace(content.substr(0, begin_index))
	var suffix := _trim_left_newlines(content.substr(end_index))
	if suffix.is_empty():
		return "%s\n\n%s\n" % [prefix, block]
	return "%s\n\n%s\n%s" % [prefix, block, suffix]


static func _inject_host_block(content: String, block: String, tag: String) -> String:
	var close_index := content.rfind("</Project>")
	if close_index == -1:
		push_error("%s Invalid .csproj format: missing </Project>" % tag)
		return content
	var prefix := _trim_right_whitespace(content.substr(0, close_index))
	return "%s\n\n%s</Project>\n" % [prefix, block]


static func _remove_host_block(content: String, begin_marker: String, end_marker: String) -> String:
	var begin_index := content.find(begin_marker)
	if begin_index == -1:
		return content
	var end_index := content.find(end_marker, begin_index)
	if end_index == -1:
		return content
	end_index += end_marker.length()
	if end_index < content.length() and content[end_index] == "\n":
		end_index += 1
	if end_index < content.length() and content[end_index] == "\r":
		end_index += 1
	var prefix := _trim_right_whitespace(content.substr(0, begin_index))
	var suffix := _trim_left_newlines(content.substr(end_index))
	if suffix.is_empty():
		return "%s\n" % prefix
	return "%s\n\n%s" % [prefix, suffix]


static func _trim_right_whitespace(text: String) -> String:
	var end_index := text.length() - 1
	while end_index >= 0:
		var ch := text[end_index]
		if ch != " " and ch != "\t" and ch != "\r" and ch != "\n":
			break
		end_index -= 1
	return "" if end_index < 0 else text.substr(0, end_index + 1)


static func _trim_left_newlines(text: String) -> String:
	var start_index := 0
	while start_index < text.length() and (text[start_index] == "\r" or text[start_index] == "\n"):
		start_index += 1
	return text.substr(start_index)
