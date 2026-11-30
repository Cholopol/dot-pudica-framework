## Highlights

- Static service lookup is gone: `IServiceHost` and `NodeServiceExtensions.GetServices()` resolve services from the nearest host in the scene tree, while `SceneContextHost` opens nested scopes. The bootstrap owns the root provider, and the source generator, `[Inject]`, and ViewModel constructors all use that same provider.
- The addon is smaller and cleaner: 12 single-type C# files (and their `.uid` files) were merged into their owning files, scattered enums were collected into `Core/Enums.cs` and `Godot/Enums.cs`, and XML docs were trimmed to one English sentence on public API only.
- Same-instance DI binds (`TryBind` / `ReplaceBind` / `TryEnumerateBind`), idle-instance pool release, and `System.Text.Json` cache clearing on ALC unload round out this release.

## Changes

- **Dependency Injection**: Removed `ServiceLocator`, `IServiceBundle`, `IViewModelFactory` / `ISceneScope.ViewModels`, and the static `AppContext.Current`; `AppContext` now builds a `ServiceProvider` in `Initialize` and disposes it in `Dispose`.
- **Dependency Injection**: Added `IServiceHost` and `GetServices()` (nearest host, walking this node and its parents); `SceneContextHost` implements it and builds its scope from `GetParent().GetServices()`, so hosts can nest.
- **Dependency Injection**: Added `ServiceCollectionBindExtensions.TryBind/ReplaceBind/TryEnumerateBind` to bind interfaces to an already registered concrete instance, including `IEnumerable<TService>` registration.
- **Source Generator**: Generated views capture one `GetServices(this)` provider, pass it to `CreateViewModel(__services)`, and resolve constructor dependencies with `__services.GetRequiredService<T>()`; the static `__DotPudicaResolveService<T>()` helper is gone.
- **Source Generator**: `FindMember` walks base types when resolving `[Subscribe]` event paths; `TypeDisplay.ForCode()` emits `global::`-qualified names so generated code cannot collide with host namespaces.
- **ALC / Lifecycle**: `FrameworkRuntime.Reset()` no longer resets a static locator and now clears the internal `System.Text.Json` serializer cache; the unload hook only clears `GodotTargetProxyFactory`.
- **Object Pool**: Added `IObjectPool.Release()` and `IObjectFactory<T>.Release(T)` to drop idle instances while leaving the pool usable; `NodeFactory` / `SceneFactory` free idle Godot nodes immediately.
- **Window Lifecycle**: `GodotWindowManager.Forget(window, fromExitTree)` skips pooling for a window already leaving the scene tree, preventing duplicate recycling.
- **Plugin / Tooling**: `plugin.gd` now delegates host `.csproj` block sync, enabled-plugin checks, and `.gdignore` creation to the reusable `host_sync.gd`; host project lookup prefers `dotnet/project/assembly_name` and skips `addons/`; the addon gains `icon="icon.svg"` plus a new icon.
- **API Surface**: Merged `BindCommandAttribute` / `ItemsSourceAttribute` into `BindToAttribute.cs`, the interaction request pair into `InteractionRequest.cs`, messages into `MessageBus.cs`, pool interfaces into `ObjectPool.cs`, and the unload hook into `AppContext.cs`, removing the matching `.uid` files.
- **Docs**: README (EN/ZH) and the Skills capabilities / references / workflows now describe the `IServiceHost` bootstrap, `GetServices()`, `host.Services.GetRequiredService<T>()`, and initializing in `_EnterTree` before children enter.
- **Samples / Tests**: Showcase bootstrap implements `IServiceHost`, all `AppContext.Current` call sites were migrated, `ServiceLocator` tests were removed, generator assertions were updated, and custom `IObjectFactory` types implement `Release`.
- **Housekeeping**: Public API comments are a single English sentence and internal types carry no docs; stale `.gitkeep` placeholders and the unused root `VERSION` file were removed, CI now checks `plugin.cfg` only, and the addon version is `1.1.4`.

## Breaking / migration

- `ServiceLocator`, `IServiceBundle`, `IViewModelFactory`, `ISceneScope.ViewModels`, and `AppContext.Current` are removed. Implement `IServiceHost` on the bootstrap node (`Services => _app.Services`), call `AppContext.Initialize` from `_EnterTree`, and resolve with `this.GetServices()` / `[Inject]` / constructor injection; recompilation is required.
- `SceneContextHost` requires its parent to be an `IServiceHost` — mount it under the bootstrap or another host. Replace `host.Scope.ViewModels.Create<T>()` in `[ViewModelFactory]` methods with `host.Services.GetRequiredService<T>()`.
- `IObjectFactory<T>` gained `Release(T)`: implement it in every custom factory (the built-in `NodeFactory` / `SceneFactory` already do), otherwise the build fails with `CS0535`.
- Views must be under a host before `_Ready` because `GetServices()` walks the tree; pooled views re-resolve on their next `_Ready`. Code that resolved from the static root provider may now receive a scene-scoped service instead.
