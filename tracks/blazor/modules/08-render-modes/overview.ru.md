---
title: "Blazor: режимы отрисовки"
lang: ru
track: blazor
kind: module
doc: overview
slug: 08-render-modes
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, render-modes, prerendering, interactive-server, webassembly, static-ssr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: режимы отрисовки

🌐 **Русский** · [English](overview.en.md)

## Коротко

Режим отрисовки определяет, где выполняется компонент и может ли он реагировать на действия. В одной странице можно сочетать статический HTML и интерактивные «острова».

## Ключевые идеи

- Static SSR — только HTML, без обработчиков.
- Interactive Server, WebAssembly, Auto — интерактивные режимы.
- Пререндеринг отрисовывает компонент на сервере до того, как он станет интерактивным.
- `RendererInfo` и `AssignedRenderMode` говорят компоненту, где он.
- Через границу режимов проходят только сериализуемые параметры.

## Минимальный пример

```razor
<Ex02_Counter Start="5" @rendermode="InteractiveServer" />
```

## Когда применять, а когда нет

- ✅ Статика по умолчанию, интерактивность там, где нужна.
- ✅ Отключённые элементы управления, пока компонент не интерактивен.
- ❌ Делегаты и несериализуемые объекты параметрами через границу.
- ❌ WebAssembly-компонент внутри серверного и наоборот.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | четыре режима, `@rendermode`, пререндеринг |
| [2. Продвинутая теория](advanced.ru.md) | острова, отключение пререндеринга, что приходит в HTML |
| [3. Экспертная теория](expert.ru.md) | границы, сериализация, подвохи, собеседование |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты, сервер и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 08 level 6` |

## Связанные материалы

- Пререквизиты: [01 · Первое приложение](../01-first-app/overview.ru.md), [05 · Жизненный цикл](../05-lifecycle/overview.ru.md)
- Дальше: [09 · DI и состояние](../09-dependency-injection-and-state/overview.ru.md)
- [React: серверный рендеринг](../../../react/overview.ru.md), [Angular: SSR и гидратация](../../../angular/overview.ru.md)
- [17 · Interactive Server подробно](../17-interactive-server-in-depth/overview.ru.md)
- [MudBlazor](../../libraries/mudblazor/overview.ru.md)
