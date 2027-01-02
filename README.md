# GroveGames.Tween

Animate any value with tweens and sequences that create no garbage, with easing, loops, punch and shake. C# for Unity and .NET.

[![Build Status](https://github.com/grovegs/Tween/actions/workflows/release.yml/badge.svg)](https://github.com/grovegs/Tween/actions/workflows/release.yml)
[![Checks](https://github.com/grovegs/Tween/actions/workflows/checks.yml/badge.svg)](https://github.com/grovegs/Tween/actions/workflows/checks.yml)
[![NuGet](https://img.shields.io/nuget/v/GroveGames.Tween)](https://www.nuget.org/packages/GroveGames.Tween)
[![Latest Release](https://img.shields.io/github/v/release/grovegs/Tween)](https://github.com/grovegs/Tween/releases/latest)

## Features

- **Core**: `ITweener` and `Tweener` in the `GroveGames.Tween` NuGet package tween floats out of the box and any other type through an `ITweenAdapter<T>` struct. Tweens of each type live in their own list, so creating, updating and canceling them allocates nothing after warm-up.
- **Builder**: `Create(from, to, duration)` returns a `TweenBuilder<T>`. `WithEase`, `WithDelay`, `WithLoops`, `WithScaledTime`, `WithUnscaledTime`, `WithToken` and `WithCompletionCallback` return a modified copy, and `Bind(state, setter)` starts the tween with a static setter that captures nothing.
- **Eases and loops**: 31 eases, `Restart` and `Yoyo` loops with an optional interval between them (any negative count loops forever), punch tweens that spring back to the start, and shake tweens that move through caller-provided points and back.
- **Sequences**: `CreateSequence()` chains tweens with `Append`, `Join`, `AppendInterval` and `AppendCallback`, and cancels them together. A sequence stays active until its last tween, callback or interval ends. Its token cancels the whole sequence, and a tween's own token still cancels just that tween. Every tween, interval and callback in a sequence runs on the sequence's time, so a tween's own `WithScaledTime` or `WithUnscaledTime` is ignored there, and a negative delay counts as zero. A sequence runs in scaled time until `WithUnscaledTime()` is called on it; it can be called before or after the steps are added and moves every step to unscaled time.
- **Validation**: A `NaN` duration, delay or interval throws `ArgumentOutOfRangeException` instead of writing `NaN` every frame.
- **Clocks and cancellation**: A tween runs in scaled time unless `WithUnscaledTime()` says otherwise, and `Update` takes the scaled and the unscaled delta. `ScheduleToken` comes from [GroveGames.Scheduling](https://github.com/grovegs/Scheduling). Handles report `IsActive` and `Cancel()` a single tween or sequence.
- **Unity**: The Unity package adds `Vector2`, `Vector3` and `Color` tweens, `CreatePunch` for `Vector3` and `CreateShake` for `Vector2` and `Vector3`. The Unity `CreatePunch` takes the punch strength and springs back from `from + strength`, while the core `CreatePunch<T, TAdapter>` takes that end value.
- **Dependency injection**: `AddTweener()` registers `ITweener` with [GroveGames.DependencyInjection](https://github.com/grovegs/DependencyInjection), logs callback exceptions with `Debug.LogException` and updates the tweener from Unity's time every frame.

## Usage

Create a tweener with a handler for exceptions thrown by adapters, setters and callbacks, and update it once per frame. Each frame updates every tween, then every sequence callback, so a tween that starts when a callback runs gets its first value before that callback. A tween, sequence or callback created during an update starts on the next one. A finished tween ends exactly at its final value: `to`, or `from` after an even number of yoyo loops and for punch and shake tweens:

```csharp
var tweener = new Tweener(Debug.LogException);

tweener.Update(deltaTime, unscaledDeltaTime);
```

Bind a tween to a state object with a static setter so it allocates nothing:

```csharp
var handle = tweener.Create(0f, 1f, 0.3f)
    .WithEase(Ease.OutQuad)
    .Bind(canvasGroup, static (alpha, group) => group.alpha = alpha);

handle.Cancel();
```

Chain tweens in a sequence:

```csharp
tweener.CreateSequence()
    .Append(tweener.Create(Vector3.one, Vector3.one * 1.2f, 0.1f), transform, static (scale, target) => target.localScale = scale)
    .Append(tweener.Create(Vector3.one * 1.2f, Vector3.one, 0.1f), transform, static (scale, target) => target.localScale = scale)
    .AppendCallback(onPressed);
```

Tween another type with an adapter:

```csharp
readonly struct DoubleAdapter : ITweenAdapter<double>
{
    public double Evaluate(in double from, in double to, float progress)
    {
        return from + (to - from) * progress;
    }
}

tweener.Create<double, DoubleAdapter>(0d, 100d, 1f).Bind(counter, static (value, target) => target.Value = value);
```

With GroveGames.DependencyInjection installed, register it in an installer and inject `ITweener`:

```csharp
builder.AddTweener();
```

## .NET

### Installation

```bash
dotnet add package GroveGames.Tween
```

## Unity

### Installation

Install the core through [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity) (`GroveGames.Tween`, which brings `GroveGames.Scheduling`), then add both packages to `Packages/manifest.json`:

```json
{
    "dependencies": {
        "com.grovegames.scheduling": "https://github.com/grovegs/Scheduling.git?path=src/GroveGames.Scheduling.Unity/Packages/com.grovegames.scheduling",
        "com.grovegames.tween": "https://github.com/grovegs/Tween.git?path=src/GroveGames.Tween.Unity/Packages/com.grovegames.tween"
    }
}
```

The core uses C# 10, so add a `csc.rsp` to `Assets/`:

```text
-langversion:10
-nullable:enable
```

## Agent Skills

The package ships an agent skill, `grovegames-tween`, with the rules for game code that uses it.

- **Unity:** the package's `Skills~` folder.
- **.NET:** `skills/grovegames-tween/SKILL.md` in the NuGet package.

## Development

```bash
dotnet test
```

The Unity EditMode tests run from `sandbox/UnityApplication` with the Unity Test Runner.

## Contributing

Contributions are welcome. Please read the [contribution guide](https://github.com/grovegs/.github/blob/main/CONTRIBUTING.md) first.

## License

Copyright © Grove Games. GroveGames.Tween is open source under the [MIT license](LICENSE).

[![Grove Games](https://raw.githubusercontent.com/grovegs/.github/main/images/grove-games.svg)](https://grove.gs)
