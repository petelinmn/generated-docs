---
title: "Редактор и проект"
lang: ru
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

# Редактор и проект

🌐 **Русский** · [English](overview.en.md)

## Коротко

Проект Unity — это папка с **ассетами**, настройками и списком пакетов. Редактор собирает из них сцены. Ссылки между ассетами держатся на идентификаторах из **.meta**-файлов.

## Ключевые идеи

- Проект — это Assets, Packages, ProjectSettings
- Ссылки держатся на GUID
- `.meta` неотделим от файла
- Кэш не коммитят
- Правки в Play временные

## Минимальный пример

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

## Когда это нужно

- **Нужно всем:** основа работы в Unity.
- **Особенно:** в команде, где конфликты в сценах обычны.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | окна и папки |
| [2. Продвинутая](advanced.ru.md) | .meta, Git |
| [3. Экспертная](expert.ru.md) | импорт, пакеты, вход в Play |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: GameObject и компоненты](../02-gameobjects-and-components/overview.ru.md)
- [Git](../../../git/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
