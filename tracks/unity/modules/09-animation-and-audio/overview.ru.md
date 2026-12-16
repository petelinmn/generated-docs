---
title: "Анимация и звук"
lang: ru
track: unity
kind: module
doc: overview
slug: 09-animation-and-audio
part: 2
levels: [1, 2, 3, 4]
tags: [unity, animator, timeline, audio-mixer, state-machine]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Анимация и звук

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Animator** переключает клипы по конечному автомату и параметрам, **Timeline** собирает сцены по времени, **Audio Mixer** управляет группами звуков.

## Ключевые идеи

- Анимация — автомат состояний
- Параметры задают переходы
- Exit Time влияет на ощущения
- Громкость логарифмична
- Сцены по времени — Timeline

## Минимальный пример

```csharp
// A model of an Animator state machine: parameters drive transitions between states.
var speed = 0.0;
var grounded = true;
var state = "Idle";

var transitions = new (string From, string To, Func<bool> When)[]
{
    ("Idle", "Run",  () => speed > 0.1),
    ("Run",  "Idle", () => speed <= 0.1),
    ("Idle", "Jump", () => !grounded),
    ("Run",  "Jump", () => !grounded),
    ("Jump", "Idle", () => grounded),
};

foreach (var (s, g) in new[] { (0.0, true), (3.0, true), (3.0, false), (3.0, true), (3.0, true), (0.0, true) })
{
    (speed, grounded) = (s, g);
    var next = transitions.FirstOrDefault(t => t.From == state && t.When()).To;   // at most one per frame
    if (next is not null) state = next;
    Console.WriteLine($"speed {speed:0} grounded {(grounded ? "yes" : "no "),-3} -> {state}");
}
```

```text
speed 0 grounded yes -> Idle
speed 3 grounded yes -> Run
speed 3 grounded no  -> Jump
speed 3 grounded yes -> Idle
speed 3 grounded yes -> Run
speed 0 grounded yes -> Idle
```

## Когда это нужно

- **Animator:** персонажи с состояниями.
- **Код или твины:** простые перемещения и интерфейс.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | Animator и звук |
| [2. Продвинутая](advanced.ru.md) | переходы, смешивание, микшер |
| [3. Экспертная](expert.ru.md) | стоимость, root motion, импорт |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: рендеринг](../10-rendering/overview.ru.md)
- [Асинхронность](../08-async/overview.ru.md)
- [Конечные автоматы](../../../theory-of-computation/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
