---
title: "Анимация и звук: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 09-animation-and-audio
part: 2
tags: [unity, animator, timeline, audio-mixer, state-machine]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Анимация и звук: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [GameObject и компоненты](../02-gameobjects-and-components/overview.ru.md) · **Время:** ~3 ч

Модуль об анимации персонажей, постановочных сценах и звуке. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Animator

Клип — изменение свойств во времени. **Animator Controller** — состояния и переходы с условиями по параметрам.

```csharp
public class CharacterAnimation : MonoBehaviour
{
    private static readonly int Speed = Animator.StringToHash("Speed");
    [SerializeField] private Animator animator;

    public void SetSpeed(float value) => animator.SetFloat(Speed, value);
}
```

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

## Звук

`AudioSource` играет `AudioClip`, `AudioListener` слушает (обычно на камере).

```csharp
source.PlayOneShot(clip);      // may overlap with itself
```

## Что запомнить

- Анимация — автомат состояний
- Параметры задают переходы
- Exit Time влияет на ощущения
- Громкость логарифмична
- Сцены по времени — Timeline

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Animation](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Audio Mixer](https://docs.unity.com/en-us/engine/current/manual)
