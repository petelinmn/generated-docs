---
title: "Editor and project: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 01-editor-and-project
part: 1
tags: [unity, editor, project-structure, meta-files, git]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Editor and project: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Why .meta is needed

A scene and a prefab refer not to a path but to the GUID from `.meta`. A model:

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

So `.meta` is **always** committed with its file, and assets are moved in the Project window (or both files are moved).

## Git

```gitignore
/[Ll]ibrary/
/[Tt]emp/
/[Oo]bj/
/[Ll]ogs/
/[Uu]ser[Ss]ettings/
/[Bb]uilds/
```

- Asset Serialization is **Force Text**, so that scenes are read as YAML and compared.
- Large binary files go through Git LFS.
- The UnityYAMLMerge tool helps resolve conflicts in scenes and prefabs.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Project folder structure](https://docs.unity.com/en-us/engine/6000.3/manual)
- [Unity: Version control](https://docs.unity.com/en-us/engine/current/manual)
- [Git LFS](https://git-lfs.com/)
