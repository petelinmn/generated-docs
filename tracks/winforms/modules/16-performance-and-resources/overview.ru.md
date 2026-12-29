---
title: "Производительность и ресурсы"
lang: ru
track: winforms
kind: module
doc: overview
slug: 16-performance-and-resources
part: 3
levels: [1, 2, 3, 4]
tags: [winforms, performance, memory-leak, idisposable, gdi-objects]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Производительность и ресурсы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Настольное приложение работает часами, поэтому мелкие утечки накапливаются. Основные источники — подписки на долгоживущие объекты и неосвобождённые элементы. Медлительность обычно дают лишние пересчёты компоновки, перерисовки и работа в UI-потоке.

## Ключевые идеи

- Событие долгоживущего объекта удерживает подписчика.
- Убранный элемент нужно освободить.
- `SuspendLayout` и `BeginUpdate` для массовых изменений.
- У процесса ограничено число объектов USER и GDI.
- Сначала измерение, потом оптимизация.

## Минимальный пример

```csharp
Prices.Changed += OnPricesChanged;
FormClosed += (_, _) => Prices.Changed -= OnPricesChanged;
```

## Когда применять, а когда нет

- ✅ Приложения, открытые весь день.
- ❌ Микрооптимизации без замеров.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | утечки через события, освобождение элементов |
| [2. Продвинутая теория](advanced.ru.md) | компоновка, массовые обновления, объекты USER и GDI |
| [3. Экспертная теория](expert.ru.md) | диагностика, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 16-performance-and-resources level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 16-performance-and-resources level 6` |

## Связанные материалы

- Пререквизиты: [10 · Потоки и асинхронность](../10-threading-and-async/overview.ru.md), [12 · Рисование GDI+](../12-drawing/overview.ru.md)
- Дальше: [17 · Настройки и развёртывание](../17-settings-and-deployment/overview.ru.md)
