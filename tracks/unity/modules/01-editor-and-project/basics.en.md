---
title: "Editor and project: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 01-editor-and-project
part: 1
tags: [unity, editor, project-structure, meta-files, git]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Editor and project: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [C#](../../../csharp/overview.en.md) · **Time:** ~2 h

The module is about what a project consists of and how to keep it in Git. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## Editor windows

| Window | Purpose |
|---|---|
| Hierarchy | objects of the open scene |
| Scene | placing objects |
| Game | what the camera sees |
| Inspector | properties of the selected object or asset |
| Project | project files |
| Console | messages and errors |

Changes made in Play mode are **lost** after stopping (except changes to assets, for example a `ScriptableObject`).

## Project structure

| Folder | What | In Git |
|---|---|---|
| `Assets/` | your scenes, scripts, resources and `.meta` | yes |
| `Packages/` | `manifest.json` and the lock file | yes |
| `ProjectSettings/` | project settings | yes |
| `Library/` | import cache | no |
| `Temp/`, `Logs/`, `UserSettings/`, `Builds/` | temporary and personal | no |

## What to remember

- A project is Assets, Packages, ProjectSettings
- References rely on GUIDs
- `.meta` is inseparable from its file
- The cache is not committed
- Edits in Play are temporary

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Project folder structure](https://docs.unity.com/en-us/engine/6000.3/manual)
- [Unity: Version control](https://docs.unity.com/en-us/engine/current/manual)
- [Git LFS](https://git-lfs.com/)
