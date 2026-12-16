---
title: "Данные и архитектура: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 07-data-and-architecture
part: 2
tags: [unity, scriptableobject, events, architecture, dependencies]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Данные и архитектура: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Скрипты и жизненный цикл](../03-scripting-and-lifecycle/overview.ru.md), [Проектирование ПО](../../../software-design/overview.ru.md) · **Время:** ~3 ч

Модуль о данных, событиях и зависимостях между частями игры. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## ScriptableObject

```csharp
[CreateAssetMenu(menuName = "Game/Enemy data")]
public class EnemyData : ScriptableObject
{
    public int maxHealth = 30;
    public float speed = 2f;
}

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyData data;
    private int _health;

    void Awake() => _health = data.maxHealth;
}
```

Тысяча врагов ссылается на один ассет, а дизайнер меняет числа без кода.

## Общий ассет и состояние

```csharp
// A model of ScriptableObject: many objects share one asset, so writes are visible to everyone.
var goblinData = new EnemyData { MaxHealth = 30 };
var first = new Enemy(goblinData);
var second = new Enemy(goblinData);

first.Health -= 10;                                   // runtime state lives in the instance
Console.WriteLine($"instance state:  first {first.Health}, second {second.Health}, asset {goblinData.MaxHealth}");

first.Data.MaxHealth -= 10;                           // writing into the shared asset
Console.WriteLine($"asset changed:   second sees max {second.Data.MaxHealth}, new enemy starts with {new Enemy(goblinData).Health}");

class EnemyData { public int MaxHealth; }
class Enemy(EnemyData data)
{
    public EnemyData Data = data;
    public int Health = data.MaxHealth;
}
```

```text
instance state:  first 20, second 30, asset 30
asset changed:   second sees max 20, new enemy starts with 20
```

Изменяемое состояние — в экземпляре. Запись в ассет видна всем, а в редакторе ещё и сохраняется после Play.

## Что запомнить

- Данные отдельно от сцены
- Состояние в экземпляре
- Подписка требует отписки
- Зависимости явные
- Правила — обычный C#

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: ScriptableObject](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object)
