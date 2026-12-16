---
title: "Данные и архитектура: продвинутая теория"
lang: ru
track: unity
kind: module
doc: advanced
slug: 07-data-and-architecture
part: 2
tags: [unity, scriptableobject, events, architecture, dependencies]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Данные и архитектура: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## События

```csharp
public class Health : MonoBehaviour
{
    public event Action<int> Changed;
    public void Damage(int amount) => Changed?.Invoke(_points -= amount);
    private int _points = 100;
}
```

```csharp
// A subscription that is never removed keeps a "destroyed" object alive and called.
var score = new Score();
for (var level = 1; level <= 3; level++)
{
    var hud = new Hud(level);
    score.Changed += hud.Show;          // no matching -= when the level is unloaded
}
score.Add(10);
Console.WriteLine($"handlers still attached: {score.HandlerCount}");

class Score
{
    public event Action<int>? Changed;
    private int _value;
    public int HandlerCount => Changed?.GetInvocationList().Length ?? 0;
    public void Add(int points) => Changed?.Invoke(_value += points);
}
class Hud(int level)
{
    public void Show(int value) => Console.WriteLine($"HUD of level {level}: {value}");
}
```

```text
HUD of level 1: 10
HUD of level 2: 10
HUD of level 3: 10
handlers still attached: 3
```

Отписывайтесь там же, где подписывались: `OnEnable` и `OnDisable`.

## Зависимости

| Способ | Когда |
|---|---|
| поле в инспекторе | связи внутри префаба или сцены |
| передача при создании (`Init`) | объекты, созданные кодом |
| сервис из корня сцены | общие системы |
| singleton | редко: скрытая зависимость и порядок |

## Разделение

Правила игры пишут обычными классами C#, а `MonoBehaviour` остаётся тонким слоем: так их можно тестировать без сцены.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: ScriptableObject](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object)
