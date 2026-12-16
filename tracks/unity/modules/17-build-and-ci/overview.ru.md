---
title: "Сборка и CI"
lang: ru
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

# Сборка и CI

🌐 **Русский** · [English](overview.en.md)

## Коротко

Игру собирают под платформы из редактора или из командной строки (`-batchmode`). Скриптовый бэкенд — **Mono** или **IL2CPP**. CI прогоняет тесты и сборки без человека.

## Ключевые идеи

- Сборку описывают кодом
- Код выхода важен
- IL2CPP вырезает лишнее
- Секреты в хранилище CI
- Проверяйте сборку игрока

## Минимальный пример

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

## Когда это нужно

- **Нужно:** любая команда и регулярные релизы.
- **Можно вручную:** одиночный прототип.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | бэкенды и скрипт сборки |
| [2. Продвинутая](advanced.ru.md) | командная строка и CI |
| [3. Экспертная](expert.ru.md) | stripping, размер, подпись |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: переход на CoreCLR](../18-coreclr-migration/overview.ru.md)
- [Ассеты и Addressables](../11-assets-and-addressables/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
- [Git](../../../git/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
