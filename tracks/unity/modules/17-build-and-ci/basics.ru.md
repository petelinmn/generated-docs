---
title: "Сборка и CI: базовая теория"
lang: ru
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

# Сборка и CI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Тестирование](../12-testing/overview.ru.md), [CI/CD](../../../cicd/overview.ru.md) · **Время:** ~3 ч

Модуль о платформах, бэкендах и автоматизации. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Платформы и бэкенды

| Бэкенд | Что делает |
|---|---|
| Mono | JIT, быстрая сборка |
| IL2CPP | преобразует IL в C++ и компилирует: обязателен на части платформ |

Под каждую платформу нужен свой модуль поддержки в Hub.

## Скрипт сборки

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

## Что запомнить

- Сборку описывают кодом
- Код выхода важен
- IL2CPP вырезает лишнее
- Секреты в хранилище CI
- Проверяйте сборку игрока

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Editor command line arguments](https://docs.unity.com/en-us/engine/6000.7/manual/unity-editor/command-line-arguments/editor)
- [Unity: Test Framework command line](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/test-framework-introduction/reference-command-line)
