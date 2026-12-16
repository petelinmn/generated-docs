---
title: "Переход на CoreCLR: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 18-coreclr-migration
part: 3
tags: [unity, coreclr, migration, domain-reload, static-state]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Переход на CoreCLR: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Скрипты и жизненный цикл](../03-scripting-and-lifecycle/overview.ru.md), [C#](../../../csharp/overview.ru.md) · **Время:** ~2 ч

Модуль о том, что проверить в своём проекте. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Что меняется

| Сейчас (Mono) | CoreCLR |
|---|---|
| домен перезагружается, статика очищается | перезагрузки домена нет |
| сборщик Boehm | сборщик мусора .NET |
| старый профиль .NET | современные библиотеки |

> ⚠️ Проверить: сроки и подробности Unity 7 — по официальным объявлениям на момент чтения; язык, профиль и API могут измениться.

## Статика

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

Без сброса счёт и подписки накапливаются от запуска к запуску.

## Что запомнить

- Unity идёт на CoreCLR
- Статика не сбрасывается сама
- Подписки и потоки удерживают код
- GC другой
- Готовиться можно уже сейчас

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity 6.7 LTS is now available](https://unity.com/blog/unity-6.7-lts-is-now-available)
- [Unity: Enter Play mode without domain reload](https://docs.unity3d.com/6000.5/Documentation/Manual/domain-reloading.html)
- [.NET: AssemblyLoadContext unloadability](https://learn.microsoft.com/en-us/dotnet/standard/assembly/unloadability)
