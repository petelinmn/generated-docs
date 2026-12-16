---
title: "Unity"
lang: en
track: unity
kind: track
doc: overview
slug: unity
tags: [unity, game-development, csharp]
versions: "Unity 6.7 LTS"
default_level: 4
status: draft
updated: 2026-12-14
---

# Unity

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Unity is an engine and editor for building games and interactive 2D and 3D applications. A game is made of scenes, objects in a scene (GameObject) get behaviour through components, and your own logic is written as C# scripts. A project can be built for desktop systems, mobile devices, consoles and the web. Unity 6.7 LTS is the last release of the Unity 6 line; the next one, Unity 7, moves to CoreCLR.

## Environment

| What | Tool |
|---|---|
| Editor | Unity Hub and Unity 6.7 LTS |
| Code editor | Visual Studio, Rider or VS Code |
| Tests | Unity Test Framework (based on NUnit) |
| Module code | levels 1–4 have no `code/`; examples live in the documents |

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Modules are generated at detail level **4** (theory and self-check, no code) by default, see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Editor and project](modules/01-editor-and-project/overview.en.md) — scenes, editor windows, project layout, Git for Unity
- [02 · GameObjects and components](modules/02-gameobjects-and-components/overview.en.md) — Transform, composition, prefabs
- [03 · Scripting and lifecycle](modules/03-scripting-and-lifecycle/overview.en.md) — MonoBehaviour, `Awake`, `Start`, `Update`, serialization
- [04 · Physics](modules/04-physics/overview.en.md) — Rigidbody, colliders, collisions and triggers
- [05 · Input](modules/05-input/overview.en.md) — Input System: actions, devices
- [06 · UI](modules/06-ui/overview.en.md) — uGUI and UI Toolkit

### Part 2. Advanced topics

- [07 · Data and architecture](modules/07-data-and-architecture/overview.en.md) — ScriptableObject, events, dependencies
- [08 · Asynchrony](modules/08-async/overview.en.md) — coroutines, `Awaitable`, threads
- [09 · Animation and audio](modules/09-animation-and-audio/overview.en.md) — Animator, Timeline, mixer
- [10 · Rendering](modules/10-rendering/overview.en.md) — URP and HDRP, materials, lighting, cameras
- [11 · Assets and Addressables](modules/11-assets-and-addressables/overview.en.md) — importing, loading on demand
- [12 · Testing](modules/12-testing/overview.en.md) — EditMode and PlayMode tests

### Part 3. Expert topics

- [13 · Performance](modules/13-performance/overview.en.md) — Profiler, memory, garbage collector, object pools
- [14 · DOTS](modules/14-dots/overview.en.md) — ECS, Job System, Burst
- [15 · Shaders](modules/15-shaders/overview.en.md) — Shader Graph and HLSL
- [16 · Multiplayer](modules/16-multiplayer/overview.en.md) — Netcode, server authority, latency
- [17 · Build and CI](modules/17-build-and-ci/overview.en.md) — platforms, IL2CPP, batch mode
- [18 · Moving to CoreCLR](modules/18-coreclr-migration/overview.en.md) — what changes in Unity 7

## Related tracks

- [C# / .NET](../csharp/overview.en.md) — the scripting language of Unity
- [Git](../git/overview.en.md) — version control of the project
- [Glossary](glossary.en.md) — short explanations of the track terms

## Sources

- [Unity Manual](https://docs.unity.com/en-us/engine/current/manual)
- [Unity 6.7 LTS](https://unity.com/blog/unity-6.7-lts-is-now-available)
