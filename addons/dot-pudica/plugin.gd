@tool
extends EditorPlugin

const HostSync = preload("res://addons/dot-pudica/host_sync.gd")
const LOG_PREFIX := "[DotPudica]"

const HOST_BLOCK := """<!-- DotPudica:Begin -->
  <PropertyGroup>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <DefaultItemExcludes>$(DefaultItemExcludes);tests/DotPudica.Tests/**;benchmarks/**</DefaultItemExcludes>
  </PropertyGroup>

  <ItemGroup>
    <Compile Remove="addons/dot-pudica/**/*.cs" />
    <Compile Remove="tests/DotPudica.Tests/**/*.cs" />
    <Compile Remove="benchmarks/**/*.cs" />
  </ItemGroup>

  <ItemGroup>
    <PackageReference Include="CommunityToolkit.Mvvm" Version="8.4.0" />
    <PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.0.1" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="addons/dot-pudica/Core/DotPudica.Core.csproj" />
    <ProjectReference Include="addons/dot-pudica/Godot/DotPudica.Godot.csproj" />
    <ProjectReference Include="addons/dot-pudica/SourceGenerator/DotPudica.SourceGenerator.csproj"
                      OutputItemType="Analyzer"
                      ReferenceOutputAssembly="false" />
  </ItemGroup>
<!-- DotPudica:End -->
"""

func _enter_tree() -> void:
    print("[DotPudica] Plugin enabled.")
    _remove_legacy_tests_gdignore()
    HostSync.ignore_tests_dir("res://tests/DotPudica.Tests")
    _ensure_benchmarks_gdignore()
    HostSync.update(true, LOG_PREFIX, HOST_BLOCK)


func _exit_tree() -> void:
    if not HostSync.is_still_enabled(self):
        HostSync.update(false, LOG_PREFIX, HOST_BLOCK)
        print("[DotPudica] Plugin disabled; host project block removed if present.")
    else:
        print("[DotPudica] Plugin reloading; host project block kept.")


func _remove_legacy_tests_gdignore() -> void:
    var legacy_ignore := ProjectSettings.globalize_path("res://tests/.gdignore")
    if FileAccess.file_exists(legacy_ignore):
        DirAccess.remove_absolute(legacy_ignore)
        print("[DotPudica] Removed obsolete tests/.gdignore so Integration remains visible.")


func _ensure_benchmarks_gdignore() -> void:
    var benchmarks_dir := ProjectSettings.globalize_path("res://benchmarks")
    if not DirAccess.dir_exists_absolute(benchmarks_dir):
        return

    var ignore_path := benchmarks_dir.path_join(".gdignore")
    if FileAccess.file_exists(ignore_path):
        return

    var file := FileAccess.open(ignore_path, FileAccess.WRITE)
    if file == null:
        push_warning("[DotPudica] Could not create benchmarks/.gdignore")
        return

    file.store_string("# Ignore BenchmarkDotNet project from Godot import / C# UID generation.\n")
    file.close()
    print("[DotPudica] Created benchmarks/.gdignore")
