---
title: "Архитектура приложения"
lang: ru
track: winforms
kind: module
doc: overview
slug: 14-application-architecture
part: 3
levels: [1, 2, 3, 4]
tags: [winforms, mvp, mvvm, dependency-injection, generic-host]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Архитектура приложения

🌐 **Русский** · [English](overview.en.md)

## Коротко

Когда вся логика лежит в обработчиках формы, её нельзя проверить без окна и трудно менять. Разделяют форму (что показать) и класс с правилами: презентер (MVP) или модель представления (MVVM). Зависимости собирает контейнер DI.

## Ключевые идеи

- Форма только показывает и сообщает о действиях.
- MVP: презентер управляет формой через интерфейс.
- MVVM: форма привязана к модели представления.
- `Generic Host` даёт DI, конфигурацию и журналы.

## Минимальный пример

```csharp
public interface IOrderView
{
    string Customer { get; }
    event EventHandler? SaveRequested;
}
```

## Когда применять, а когда нет

- ✅ Приложение, которое будут развивать и тестировать.
- ❌ Утилита из одной формы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | зачем разделять, MVP |
| [2. Продвинутая теория](advanced.ru.md) | MVVM с командами, DI и Generic Host |
| [3. Экспертная теория](expert.ru.md) | выбор подхода, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 14-application-architecture level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 14-application-architecture level 6` |

## Связанные материалы

- Пререквизиты: [06 · Привязка данных](../06-data-binding/overview.ru.md), [09 · Меню и панели](../09-menus-and-toolbars/overview.ru.md)
- Дальше: [15 · Тестирование](../15-testing/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md)
