---
title: "Данные и архитектура"
lang: ru
track: unity
kind: module
doc: overview
slug: 07-data-and-architecture
part: 2
levels: [1, 2, 3, 4]
tags: [unity, scriptableobject, events, architecture, dependencies]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Данные и архитектура

🌐 **Русский** · [English](overview.en.md)

## Коротко

**ScriptableObject** хранит данные в ассете отдельно от сцены. Связи между системами делают **событиями** и явными зависимостями, а не поиском объектов.

## Ключевые идеи

- Данные отдельно от сцены
- Состояние в экземпляре
- Подписка требует отписки
- Зависимости явные
- Правила — обычный C#

## Минимальный пример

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

## Когда это нужно

- **Нужно:** как только систем больше двух.
- **Не усложняйте:** прототипу хватит полей в инспекторе.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | ScriptableObject и состояние |
| [2. Продвинутая](advanced.ru.md) | события и зависимости |
| [3. Экспертная](expert.ru.md) | жизнь ассета, каналы событий, сборки |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: асинхронность](../08-async/overview.ru.md)
- [Тестирование](../12-testing/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md)
- [C#: события](../../../csharp/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
