---
title: "Blazor: привязка данных и события"
lang: ru
track: blazor
kind: module
doc: overview
slug: 03-data-binding-and-events
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [blazor, data-binding, event-handling, event-callback, async-await]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: привязка данных и события

🌐 **Русский** · [English](overview.en.md)

## Коротко

Привязка связывает поле компонента с элементом ввода в обе стороны, а обработчики `@on{event}` вызывают методы C# в ответ на события DOM. После обработчика Blazor сам перерисовывает компонент.

## Ключевые идеи

- `@bind` — значение и обработчик изменения в одной записи; по умолчанию срабатывает на `change`.
- `@bind:event="oninput"` обновляет на каждый ввод, `@bind:after` запускает код после записи значения.
- Связь «родитель ↔ ребёнок»: параметр `Value` и `EventCallback<T> ValueChanged`, в разметке `@bind-Value`.
- `EventCallback` перерисовывает получателя события, обычный делегат `Action` — нет.
- В async-обработчике отрисовка происходит на первом незавершённом `await` и в конце.
- Из чужого потока интерфейс обновляют через `InvokeAsync(StateHasChanged)`.

## Минимальный пример

```razor
<input @bind="name" @bind:event="oninput" />
<button @onclick="() => name = string.Empty">clear</button>
<p>Hello, @name</p>

@code {
    private string name = "";
}
```

## Когда применять, а когда нет

- ✅ `@bind` — для обычных полей ввода.
- ✅ `@bind:get`/`@bind:set` — когда значение надо преобразовать или поле приходит от родителя.
- ❌ `oninput` без нужды в Interactive Server: каждое нажатие клавиши уходит по сети.
- ❌ `async void` в обработчиках.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `@bind`, события и их аргументы |
| [2. Продвинутая теория](advanced.ru.md) | `get`/`set`, `@bind-Value`, культура, отрисовка вокруг `await` |
| [3. Экспертная теория](expert.ru.md) | `EventCallback`, диспетчер, справочник, подвохи, собеседование |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 4 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты и [решения упражнений](code/Solutions/) |
| [6. Тесты](code/Tests/) | `dotnet test` в папке `code/` |

## Связанные материалы

- Пререквизиты: [02 · Компоненты и Razor](../02-components-and-razor/overview.ru.md)
- Дальше: [04 · Композиция компонентов](../04-component-composition/overview.ru.md)
- [C#: делегаты, события и лямбды](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md), [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)
