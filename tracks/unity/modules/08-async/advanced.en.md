---
title: "Asynchrony: advanced theory"
lang: en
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

# Asynchrony: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Awaitable

```csharp
async Awaitable Spawn()
{
    await Awaitable.WaitForSecondsAsync(2f, destroyCancellationToken);
    Instantiate(enemyPrefab);
}
```

| Method | When it continues |
|---|---|
| `NextFrameAsync` | on the next frame |
| `EndOfFrameAsync` | at the end of the frame |
| `FixedUpdateAsync` | after the physics step |
| `WaitForSecondsAsync` | after game time |
| `BackgroundThreadAsync` | on a background thread |
| `MainThreadAsync` | back on the main one |

`Awaitable` instances are pooled: the same one **must not** be awaited twice.

## Cancellation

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

`destroyCancellationToken` is cancelled when the object is destroyed; get it before destroying.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Awaitable](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/awaitable)
- [Unity: destroyCancellationToken](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour/destroycancellationtoken)
- [Unity: Event function execution order](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-update-order/execution-order)
