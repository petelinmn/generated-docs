---
title: "Скрипты и жизненный цикл: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 03-scripting-and-lifecycle
part: 1
tags: [unity, monobehaviour, lifecycle, update, serialization]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Скрипты и жизненный цикл: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [GameObject и компоненты](../02-gameobjects-and-components/overview.ru.md), [C#](../../../csharp/overview.ru.md) · **Время:** ~3 ч

Модуль о событиях жизненного цикла, времени и сериализации. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Скрипт

```csharp
public class Spinner : MonoBehaviour
{
    [SerializeField] private float degreesPerSecond = 90f;   // visible in the Inspector

    void Update() => transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f);
}
```

Имя файла должно совпадать с именем класса.

## Порядок событий

| Метод | Когда |
|---|---|
| `Awake` | при создании объекта; инициализация себя |
| `OnEnable` | при включении |
| `Start` | перед первым кадром компонента; связи с другими |
| `FixedUpdate` | на шаге физики |
| `Update` | раз в кадр |
| `LateUpdate` | после всех `Update`; например камера |
| `OnDisable`, `OnDestroy` | выключение и удаление |

## deltaTime

```csharp
// Moving "per frame" depends on the frame rate; moving "per second" does not.
foreach (var fps in new[] { 30, 60, 144 })
{
    double perFrame = 0, perSecond = 0;
    for (var frame = 0; frame < fps; frame++)          // exactly one second of game time
    {
        perFrame += 0.1;                               // position += speed;
        perSecond += 5.0 * (1.0 / fps);                // position += speed * Time.deltaTime;
    }
    Console.WriteLine($"{fps,3} fps: per frame {perFrame:0.0} m, with deltaTime {perSecond:0.0} m");
}
```

```text
 30 fps: per frame 3.0 m, with deltaTime 5.0 m
 60 fps: per frame 6.0 m, with deltaTime 5.0 m
144 fps: per frame 14.4 m, with deltaTime 5.0 m
```

Движение «за кадр» зависит от частоты кадров, поэтому скорости умножают на `Time.deltaTime`.

## Что запомнить

- Движок вызывает ваши методы
- `Awake` — себя, `Start` — связи
- Физика живёт фиксированным шагом
- Скорости умножают на `deltaTime`
- Инспектор перекрывает код

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Event function execution order](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-update-order/execution-order)
- [Unity: Fixed updates](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-time-and-frame-rate/fixed-updates)
- [Unity: Time.maximumDeltaTime](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/time/maximumdeltatime)
