---
title: "Производительность"
lang: ru
track: unity
kind: module
doc: overview
slug: 13-performance
part: 3
levels: [1, 2, 3, 4]
tags: [unity, performance, profiler, garbage-collection, object-pool]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Производительность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Бюджет кадра при 60 fps — около 16,7 мс. Сначала **измеряют** Profiler’ом, затем убирают лишние **выделения памяти**, переиспользуют объекты и сокращают работу.

## Ключевые идеи

- Сначала измерить
- Кадр имеет бюджет
- Мусор вызывает паузы
- Переиспользуйте
- Мерьте на устройстве

## Минимальный пример

```csharp
// An object pool: create a few, reuse them forever.
var pool = new Pool<Bullet>(() => new Bullet());
var active = new Queue<Bullet>();
for (var shot = 0; shot < 1000; shot++)
{
    active.Enqueue(pool.Get());
    if (active.Count > 5) pool.Return(active.Dequeue());     // a bullet lives for 5 shots
}
Console.WriteLine($"shots: 1000, bullets ever created: {pool.Created}");

class Bullet { }
class Pool<T>(Func<T> create)
{
    private readonly Stack<T> _free = new();
    public int Created;
    public T Get() { if (_free.TryPop(out var item)) return item; Created++; return create(); }
    public void Return(T item) => _free.Push(item);
}
```

```text
shots: 1000, bullets ever created: 6
```

## Когда это нужно

- **Нужно:** мобильные и VR, просадки кадра.
- **Не заранее:** не усложняйте код без замеров.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | бюджет и мусор |
| [2. Продвинутая](advanced.ru.md) | пулы и источники |
| [3. Экспертная](expert.ru.md) | GC, распределение работы, инструменты |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: DOTS](../14-dots/overview.ru.md)
- [Ассеты и память](../11-assets-and-addressables/overview.ru.md)
- [C#: память](../../../csharp/overview.ru.md)
- [Профилирование](../../../observability/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
