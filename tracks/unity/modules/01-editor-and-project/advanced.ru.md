---
title: "Редактор и проект: продвинутая теория"
lang: ru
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

# Редактор и проект: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Почему нужны .meta

Сцена и префаб ссылаются не на путь, а на GUID из `.meta`. Модель:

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

Поэтому `.meta` **всегда** коммитят вместе с файлом, а перемещают ассеты в окне Project (или переносят оба файла).

## Git

```gitignore
/[Ll]ibrary/
/[Tt]emp/
/[Oo]bj/
/[Ll]ogs/
/[Uu]ser[Ss]ettings/
/[Bb]uilds/
```

- Asset Serialization — **Force Text**, чтобы сцены читались как YAML и сравнивались.
- Крупные бинарные файлы — через Git LFS.
- Конфликты в сценах и префабах помогает разрешать инструмент слияния UnityYAMLMerge.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Project folder structure](https://docs.unity.com/en-us/engine/6000.3/manual)
- [Unity: Version control](https://docs.unity.com/en-us/engine/current/manual)
- [Git LFS](https://git-lfs.com/)
