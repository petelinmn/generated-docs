---
title: "Переход на CoreCLR"
lang: ru
track: unity
kind: module
doc: overview
slug: 18-coreclr-migration
part: 3
levels: [1, 2, 3, 4]
tags: [unity, coreclr, migration, domain-reload, static-state]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Переход на CoreCLR

🌐 **Русский** · [English](overview.en.md)

## Коротко

Unity 6.7 LTS закладывает переход на **CoreCLR** — современный runtime .NET; **Unity 7** ожидается в начале 2027 года. Главное изменение для кода: **перезагрузки домена** больше не будет, и статическое состояние не сбрасывается само.

## Ключевые идеи

- Unity идёт на CoreCLR
- Статика не сбрасывается сама
- Подписки и потоки удерживают код
- GC другой
- Готовиться можно уже сейчас

## Минимальный пример

```csharp
// Why statics matter without a domain reload: state and subscriptions survive the next run.
Play("run 1");
Play("run 2");
Game.Reset();
Play("run 3 after reset");

void Play(string name)
{
    Game.Scored += points => { };                 // a subscription made on every start
    Game.Score += 10;
    Console.WriteLine($"{name,-18} score {Game.Score}, subscribers {Game.Count}");
}

static class Game
{
    public static int Score;
    public static event Action<int>? Scored;
    public static int Count => Scored?.GetInvocationList().Length ?? 0;
    public static void Reset() { Score = 0; Scored = null; }
}
```

```text
run 1              score 10, subscribers 1
run 2              score 20, subscribers 2
run 3 after reset  score 10, subscribers 1
```

## Когда это нужно

- **Сейчас:** писать новый код без расчёта на перезагрузку домена.
- **Переход:** после проверки плагинов и тестов.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | что меняется, статика |
| [2. Продвинутая](advanced.ru.md) | подготовка и выгрузка кода |
| [3. Экспертная](expert.ru.md) | контексты, GC, план |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Сборка и CI](../17-build-and-ci/overview.ru.md)
- [Производительность: GC](../13-performance/overview.ru.md)
- [C# и .NET](../../../csharp/overview.ru.md)
- [Компиляторы и JIT](../../../compilers/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
