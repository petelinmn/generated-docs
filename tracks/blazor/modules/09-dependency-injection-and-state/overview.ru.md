---
title: "Blazor: DI и состояние"
lang: ru
track: blazor
kind: module
doc: overview
slug: 09-dependency-injection-and-state
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, dependency-injection, state-management, persistent-state, prerendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: DI и состояние

🌐 **Русский** · [English](overview.en.md)

## Коротко

Сервисы приходят в компоненты из DI, но времена жизни в Blazor ведут себя иначе, чем в веб-API. Общее состояние держат в сервисе с событием, а между пререндерингом и интерактивностью его сохраняют.

## Ключевые идеи

- `@inject` и `[Inject]` получают сервис.
- В Interactive Server `Scoped` живёт, пока жив circuit, а не один запрос.
- `Singleton` общий для всех пользователей.
- Контейнер состояния: данные и событие `Changed`.
- `[PersistentState]` переносит данные из пререндеринга.
- `OwningComponentBase` даёт компоненту собственный scope.

## Минимальный пример

```razor
@inject CartState Cart

<span>@Cart.Items.Count</span>
```

## Когда применять, а когда нет

- ✅ Scoped-сервис — для состояния пользователя.
- ✅ Адрес страницы — для того, чем делятся ссылкой.
- ❌ Данные пользователя в singleton или статическом поле.
- ❌ Глобальное хранилище для того, что нужно одному компоненту.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `@inject`, времена жизни, контейнер состояния |
| [2. Продвинутая теория](advanced.ru.md) | сохранение состояния, `OwningComponentBase` |
| [3. Экспертная теория](expert.ru.md) | keyed-сервисы, способы хранения, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты, сервисы и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 09 level 6` |

## Связанные материалы

- Пререквизиты: [08 · Режимы отрисовки](../08-render-modes/overview.ru.md)
- Дальше: [10 · Данные и HTTP](../10-data-and-http/overview.ru.md)
- [C#: DI и конфигурация](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- [Angular: DI](../../../angular/overview.ru.md)
