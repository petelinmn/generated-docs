---
title: "Переход на CoreCLR: продвинутая теория"
lang: ru
track: unity
kind: module
doc: advanced
slug: 18-coreclr-migration
part: 3
tags: [unity, coreclr, migration, domain-reload, static-state]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Переход на CoreCLR: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Что сделать уже сейчас

1. Включить вход в Play без перезагрузки домена и найти ошибки.
2. Сбрасывать статику: вручную или атрибутами.

```csharp
public static class Game
{
    [AutoStaticsCleanup] public static int Score;
    [NoAutoStaticsCleanup] public static readonly int MaxScore = 100;
}
```

3. Отписываться от статических событий.
4. Проверить код, зависящий от поведения Mono (в 6.7 есть представление Project Auditor).

## Выгрузка кода

```csharp
// CoreCLR can unload code through AssemblyLoadContext, if nothing references it.
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
#pragma warning disable IL2026, IL2058, IL3000   // trimming analyzers, irrelevant here

var free = LoadAndUnload(keepReference: false, out _);
var held = LoadAndUnload(keepReference: true, out var leak);
for (var i = 0; i < 10 && free.IsAlive; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); }

Console.WriteLine($"context without references: {(free.IsAlive ? "still loaded" : "unloaded")}");
Console.WriteLine($"context with a reference:   {(held.IsAlive ? "still loaded" : "unloaded")}");
GC.KeepAlive(leak);

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference LoadAndUnload(bool keepReference, out object? kept)
{
    var context = new AssemblyLoadContext("user code", isCollectible: true);
    var assembly = context.LoadFromAssemblyPath(typeof(Marker).Assembly.Location);
    var instance = assembly.CreateInstance(typeof(Marker).FullName!);
    kept = keepReference ? instance : null;       // something long-lived holds the object
    context.Unload();
    return new WeakReference(context);
}

public class Marker { }
```

```text
context without references: unloaded
context with a reference:   still loaded
```

Контекст выгружается, только если на его объекты никто не ссылается: ссылка из долгоживущего объекта удерживает старый код.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity 6.7 LTS is now available](https://unity.com/blog/unity-6.7-lts-is-now-available)
- [Unity: Enter Play mode without domain reload](https://docs.unity3d.com/6000.5/Documentation/Manual/domain-reloading.html)
- [.NET: AssemblyLoadContext unloadability](https://learn.microsoft.com/en-us/dotnet/standard/assembly/unloadability)
