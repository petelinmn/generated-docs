---
title: "Производительность: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 13-performance
part: 3
tags: [unity, performance, profiler, garbage-collection, object-pool]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Скрипты и жизненный цикл](../03-scripting-and-lifecycle/overview.ru.md), [Рендеринг](../10-rendering/overview.ru.md) · **Время:** ~3 ч

Модуль о бюджете кадра, мусоре и пулах. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Бюджет

| Частота | Кадр |
|---|---|
| 30 fps | 33,3 мс |
| 60 fps | 16,7 мс |
| 120 fps | 8,3 мс |

Profiler показывает, где уходит время: скрипты, физика, рендеринг, GC. Мерить надо на целевом устройстве в сборке, а не только в редакторе.

## Мусор

```csharp
// Allocations per "frame": the garbage a collector will later have to collect.
var enemies = Enumerable.Range(0, 100).ToList();
var buffer = new List<int>(100);

Console.WriteLine($"LINQ every frame:  {PerFrame(() => _ = enemies.Where(e => e % 2 == 0).ToList())} bytes");
Console.WriteLine($"reused list:       {PerFrame(() => { buffer.Clear(); foreach (var e in enemies) if (e % 2 == 0) buffer.Add(e); })} bytes");

static long PerFrame(Action frame)
{
    for (var i = 0; i < 100; i++) frame();                 // warm up
    var before = GC.GetAllocatedBytesForCurrentThread();
    for (var i = 0; i < 1000; i++) frame();
    return (GC.GetAllocatedBytesForCurrentThread() - before) / 1000;
}
```

```text
LINQ every frame:  744 bytes
reused list:       0 bytes
```

Цифры получены на .NET 11; в Unity другой сборщик, но правило то же: чем меньше выделений в кадре, тем реже паузы.

## Что запомнить

- Сначала измерить
- Кадр имеет бюджет
- Мусор вызывает паузы
- Переиспользуйте
- Мерьте на устройстве

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Profiler](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: ObjectPool](https://docs.unity.com/en-us/engine/current/manual)
