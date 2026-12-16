---
title: "Editor and project"
lang: en
track: unity
kind: module
doc: overview
slug: 01-editor-and-project
part: 1
levels: [1, 2, 3, 4]
tags: [unity, editor, project-structure, meta-files, git]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Editor and project

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A Unity project is a folder with **assets**, settings and a package list. The editor builds scenes out of them. References between assets rely on identifiers from **.meta** files.

## Key ideas

- A project is Assets, Packages, ProjectSettings
- References rely on GUIDs
- `.meta` is inseparable from its file
- The cache is not committed
- Edits in Play are temporary

## Minimal example

```csharp
// A model of how Unity references assets: by the GUID in the .meta file, not by the path.
var project = new Project();
project.Add("Art/hero.png");
var sceneReference = project.GuidOf("Art/hero.png");   // this is what the scene file stores

project.MoveWithMeta("Art/hero.png", "Characters/hero.png");
Console.WriteLine($"moved with .meta:    {project.Resolve(sceneReference)}");

project.MoveWithoutMeta("Characters/hero.png", "Heroes/hero.png");
Console.WriteLine($"moved without .meta: {project.Resolve(sceneReference)}");

class Project
{
    private readonly Dictionary<string, string> _meta = new();   // path -> guid
    private int _next;

    public void Add(string path) => _meta[path] = $"guid-{++_next}";
    public string GuidOf(string path) => _meta[path];
    public void MoveWithMeta(string from, string to) { _meta[to] = _meta[from]; _meta.Remove(from); }
    public void MoveWithoutMeta(string from, string to) { _meta.Remove(from); Add(to); }   // a new .meta is generated
    public string Resolve(string guid) => _meta.FirstOrDefault(p => p.Value == guid).Key ?? "Missing (reference is broken)";
}
```

```text
moved with .meta:    Characters/hero.png
moved without .meta: Missing (reference is broken)
```

## When you need this

- **Needed by everyone:** the basis of working in Unity.
- **Especially:** in a team where scene conflicts are common.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | windows and folders |
| [2. Advanced](advanced.en.md) | .meta, Git |
| [3. Expert](expert.en.md) | import, packages, entering Play |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: GameObjects and components](../02-gameobjects-and-components/overview.en.md)
- [Git](../../../git/overview.en.md)
- [Track glossary](../../glossary.en.md)
