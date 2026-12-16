---
title: "Асинхронность: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 08-async
part: 2
tags: [unity, coroutine, awaitable, async-await, cancellation]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Асинхронность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Скрипты и жизненный цикл](../03-scripting-and-lifecycle/overview.ru.md), [C#: async/await](../../../csharp/overview.ru.md) · **Время:** ~3 ч

Модуль об ожидании без блокировки кадра и об отмене. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Корутины

```csharp
void Start() => StartCoroutine(Fade());

IEnumerator Fade()
{
    for (float a = 1f; a > 0f; a -= Time.deltaTime)
    {
        SetAlpha(a);
        yield return null;                    // next frame
    }
}
```

Модель того, как движок продолжает итератор:

```csharp
// A model of coroutines: an iterator that the engine resumes once per frame.
var running = new List<IEnumerator<string>> { Blink("light", 2), Blink("door", 1) };
for (var frame = 1; running.Count > 0; frame++)
{
    foreach (var routine in running.ToList())
    {
        if (routine.MoveNext()) Console.WriteLine($"frame {frame}: {routine.Current}");
        else running.Remove(routine);
    }
}

static IEnumerator<string> Blink(string name, int times)
{
    for (var i = 1; i <= times; i++)
    {
        yield return $"{name} on  ({i})";     // the next line runs on the next frame
        yield return $"{name} off ({i})";
    }
}
```

```text
frame 1: light on  (1)
frame 1: door on  (1)
frame 2: light off (1)
frame 2: door off (1)
frame 3: light on  (2)
frame 4: light off (2)
```

Корутина не запускает поток: всё выполняется по очереди в главном.

## Что запомнить

- Корутина — не поток
- `Awaitable` из пула
- Отмена обязательна
- API Unity в главном потоке
- Не блокируйте кадр

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Awaitable](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/awaitable)
- [Unity: destroyCancellationToken](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour/destroycancellationtoken)
- [Unity: Event function execution order](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-update-order/execution-order)
