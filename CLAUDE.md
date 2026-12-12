# CLAUDE.md

## Package

- The core is the `GroveGames.Tween` NuGet package at `src/GroveGames.Tween` (`net10.0`, `net9.0`, `net8.0`, `netstandard2.1`). It depends on `GroveGames.Scheduling` for `ScheduleToken` and keeps its scaled or unscaled choice in Scheduling's `TimeMode` internally, without `Realtime`, and on `System.Runtime.CompilerServices.Unsafe` for netstandard2.1. Tests are in `tests/GroveGames.Tween.Tests` (xUnit v3), benchmarks in `sandbox/DotnetBenchmark`.
- `Tweener` keeps one `TweenList<T, TAdapter>` per value type and adapter, created on first use and indexed by `TweenListId<T, TAdapter>`. Floats are built in. Other types go through the generic `Create<T, TAdapter>`, `CreatePunch<T, TAdapter>` and `CreateShake<T, TAdapter>`. Lists update in creation order, then sequence callbacks.
- Exceptions from setters and callbacks go to the handler passed to the `Tweener` constructor. The tween that threw is removed and the others keep running.
- The Unity package at `src/GroveGames.Tween.Unity/Packages/com.grovegames.tween` references `GroveGames.Tween.dll` and `GroveGames.Scheduling.dll`, installed with NuGetForUnity. `TweenerExtensions` adds `Vector2`, `Vector3` and `Color` overloads on `ITweener`. They call the generic methods on the sealed `Tweener` directly when they can, because generic interface calls are slow in IL2CPP. There is no Godot addon.
- The GroveGames.DependencyInjection integration in `Integrations/GroveGames.DependencyInjection` compiles only when that package is installed. It adds `AddTweener()`, which logs exceptions with `Debug.LogException`, and `TweenerUpdater` feeds Unity's deltas to `Update` before each frame.
- A sequence's time lives in the `Tweener`'s slot for it. `WithScaledTime` and `WithUnscaledTime` on a sequence copy it onto the steps already added, so the frame loop reads each entry's own time mode and never looks up the sequence.
- Performance matters. Creating, updating and canceling tweens must not allocate after warm-up, and `TweenerAllocationTests` checks that in both xUnit and Unity.

## Code Rules

- No comments.
- Unity code uses block namespaces and C# 10.
- Every file and folder in the package needs a `.meta` with a 32-character lowercase hex GUID. Existing asmdef GUIDs must not change, because projects reference them.
- Tests are named `MethodName_Condition_Expected`, with arrange, act and assert separated by blank lines. Unity tests are EditMode tests in `Tests/Editor`.

## Agent Skills

- The rules for game code that uses this package are an agent skill. Its source is `skills/grovegames-tween/`: `SKILL.md` holds the rules that apply everywhere, `unity.md` and `godot.md` hold only what differs in that engine. An engine file is optional.
- The release writes the skill each engine package ships, the same way it copies the README and the license: `SKILL.md` followed by the engine file, when there is one. Never edit the copies under `Skills~/` or `addons/`; the next release replaces them.
- The NuGet package ships `skills/grovegames-tween/SKILL.md` as it is.
