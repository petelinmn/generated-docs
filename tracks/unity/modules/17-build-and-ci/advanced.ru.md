---
title: "Сборка и CI: продвинутая теория"
lang: ru
track: unity
kind: module
doc: advanced
slug: 17-build-and-ci
part: 3
tags: [unity, build, ci-cd, il2cpp, batchmode]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Сборка и CI: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Командная строка

```bash
Unity -batchmode -quit -projectPath . -executeMethod Build.Run -logFile build.log
```

`-executeMethod` вызывает статический метод; ошибку сообщают исключением или `EditorApplication.Exit` с ненулевым кодом. Тесты запускают отдельно и **без** `-quit`.

## Разбор аргументов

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

Свои параметры читают из `Environment.GetCommandLineArgs()`.

## CI

Кэшируют `Library/`, чтобы не импортировать всё заново; лицензию и ключи подписи хранят в секретах.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Editor command line arguments](https://docs.unity.com/en-us/engine/6000.7/manual/unity-editor/command-line-arguments/editor)
- [Unity: Test Framework command line](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/test-framework-introduction/reference-command-line)
