---
title: "Асинхронность: продвинутая теория"
lang: ru
track: unity
kind: module
doc: advanced
slug: 08-async
part: 2
tags: [unity, coroutine, awaitable, async-await, cancellation]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Асинхронность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Awaitable

```csharp
async Awaitable Spawn()
{
    await Awaitable.WaitForSecondsAsync(2f, destroyCancellationToken);
    Instantiate(enemyPrefab);
}
```

| Метод | Когда продолжится |
|---|---|
| `NextFrameAsync` | на следующем кадре |
| `EndOfFrameAsync` | в конце кадра |
| `FixedUpdateAsync` | после шага физики |
| `WaitForSecondsAsync` | через игровое время |
| `BackgroundThreadAsync` | в фоновом потоке |
| `MainThreadAsync` | обратно в главном |

Экземпляры `Awaitable` берутся из пула: **нельзя** ждать один и тот же дважды.

## Отмена

```csharp
// An async method keeps running after its owner is gone unless it is cancelled.
using var destroyed = new CancellationTokenSource();

var careless = Spawn("careless", CancellationToken.None);
var careful = Spawn("careful", destroyed.Token);

await Task.Delay(50);
Console.WriteLine("object destroyed");
destroyed.Cancel();

try { await careful; }
catch (OperationCanceledException) { Console.WriteLine("careful: cancelled"); }
await careless;

static async Task Spawn(string name, CancellationToken token)
{
    await Task.Delay(200, token);
    Console.WriteLine($"{name}: spawns an enemy");
}
```

```text
object destroyed
careful: cancelled
careless: spawns an enemy
```

`destroyCancellationToken` отменяется при удалении объекта; получите его до удаления.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Awaitable](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/awaitable)
- [Unity: destroyCancellationToken](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour/destroycancellationtoken)
- [Unity: Event function execution order](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-update-order/execution-order)
