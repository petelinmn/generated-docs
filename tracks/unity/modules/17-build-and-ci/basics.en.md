---
title: "Build and CI: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 17-build-and-ci
part: 3
tags: [unity, build, ci-cd, il2cpp, batchmode]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Build and CI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Testing](../12-testing/overview.en.md), [CI/CD](../../../cicd/overview.en.md) · **Time:** ~3 h

The module is about platforms, backends and automation. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## Platforms and backends

| Backend | What it does |
|---|---|
| Mono | JIT, a fast build |
| IL2CPP | converts IL to C++ and compiles: mandatory on some platforms |

Each platform needs its own support module in the Hub.

## A build script

```csharp
using UnityEditor;

public static class Build
{
    public static void Run()                     // static, in an Editor folder
    {
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/Main.unity" },
            locationPathName = "out/game.exe",
            target = BuildTarget.StandaloneWindows64,
        });
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            EditorApplication.Exit(1);
    }
}
```

## What to remember

- The build is described in code
- The exit code matters
- IL2CPP strips the excess
- Secrets live in the CI store
- Check the player build

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Editor command line arguments](https://docs.unity.com/en-us/engine/6000.7/manual/unity-editor/command-line-arguments/editor)
- [Unity: Test Framework command line](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/test-framework-introduction/reference-command-line)
