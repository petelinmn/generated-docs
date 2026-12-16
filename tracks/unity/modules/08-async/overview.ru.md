---
title: "Асинхронность"
lang: ru
track: unity
kind: module
doc: overview
slug: 08-async
part: 2
levels: [1, 2, 3, 4]
tags: [unity, coroutine, awaitable, async-await, cancellation]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Асинхронность

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Корутины** растягивают действие на несколько кадров в главном потоке. **`Awaitable`** даёт `async/await` с моментами кадра и переходом в фоновый поток.

## Ключевые идеи

- Корутина — не поток
- `Awaitable` из пула
- Отмена обязательна
- API Unity в главном потоке
- Не блокируйте кадр

## Минимальный пример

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

## Когда это нужно

- **Корутины:** простые последовательности во времени.
- **Awaitable:** возврат значений, отмена, фоновые расчёты.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | корутины |
| [2. Продвинутая](advanced.ru.md) | Awaitable и отмена |
| [3. Экспертная](expert.ru.md) | потоки, сравнение, jobs |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: анимация и звук](../09-animation-and-audio/overview.ru.md)
- [DOTS и Job System](../14-dots/overview.ru.md)
- [Операционные системы: потоки](../../../operating-systems/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
