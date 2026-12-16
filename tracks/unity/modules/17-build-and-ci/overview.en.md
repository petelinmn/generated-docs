---
title: "Build and CI"
lang: en
track: unity
kind: module
doc: overview
slug: 17-build-and-ci
part: 3
levels: [1, 2, 3, 4]
tags: [unity, build, ci-cd, il2cpp, batchmode]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Build and CI

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A game is built for platforms from the editor or from the command line (`-batchmode`). The scripting backend is **Mono** or **IL2CPP**. CI runs tests and builds without a person.

## Key ideas

- The build is described in code
- The exit code matters
- IL2CPP strips the excess
- Secrets live in the CI store
- Check the player build

## Minimal example

```csharp
// A model of a CI build script: parse arguments, build, return an exit code.
foreach (var commandLine in new[]
{
    "-batchmode -quit -executeMethod Build.Run -target Windows -output out/game.exe",
    "-batchmode -quit -executeMethod Build.Run -target Switch",
})
{
    var parts = commandLine.Split(' ');
    var target = Value(parts, "-target");
    var output = Value(parts, "-output");
    var code = target is "Windows" or "Linux" && output is not null ? 0 : 1;
    Console.WriteLine($"target={target}, output={output ?? "(missing)"} -> exit code {code}");
}

static string? Value(string[] args, string name)
{
    var i = Array.IndexOf(args, name);
    return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
}
```

```text
target=Windows, output=out/game.exe -> exit code 0
target=Switch, output=(missing) -> exit code 1
```

## When you need this

- **Needed:** any team and regular releases.
- **By hand is fine:** a solo prototype.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | backends and a build script |
| [2. Advanced](advanced.en.md) | the command line and CI |
| [3. Expert](expert.en.md) | stripping, size, signing |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: moving to CoreCLR](../18-coreclr-migration/overview.en.md)
- [Assets and Addressables](../11-assets-and-addressables/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- [Git](../../../git/overview.en.md)
- [Track glossary](../../glossary.en.md)
