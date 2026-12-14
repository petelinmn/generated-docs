---
title: "Blazor: привязка данных и события — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 03-data-binding-and-events
part: 1
tags: [blazor, data-binding, event-handling, event-callback, async-await]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: привязка данных и события — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/) · [6. Тесты](code/Tests/)

## Под капотом

`@bind="name"` — это атрибут `value` с отформатированным значением и обработчик `onchange`, который разбирает строку и записывает поле. Обработчики не живут в браузере: событие передаётся в .NET (в Interactive Server — по соединению SignalR), выполняется на диспетчере компонента, а в ответ в браузер уходит разница деревьев отрисовки.

```mermaid
sequenceDiagram
    participant B as Browser
    participant C as Component
    B->>C: event
    C->>C: handler starts
    C-->>B: render (first incomplete await)
    C->>C: handler completes
    C-->>B: render
```

`EventCallback` отличается от делегата тем, что помнит **получателя** — компонент, объявивший обработчик, — и после вызова уведомляет его, что состояние могло измениться.

## Справочник

### Привязка

| Запись | Назначение |
|---|---|
| `@bind="x"` | значение и событие `onchange` |
| `@bind:event="oninput"` | другое событие |
| `@bind:after="M"` | выполнить после записи |
| `@bind:get="x"`, `@bind:set="M"` | раздельные чтение и запись |
| `@bind:culture="c"` | культура преобразования |
| `@bind:format="f"` | формат даты |
| `@bind-Value="x"` | `Value` и `ValueChanged` компонента |

### События

| Запись | Тип аргумента |
|---|---|
| `@onclick`, `@ondblclick`, `@onmousemove` | `MouseEventArgs` |
| `@onkeydown`, `@onkeyup` | `KeyboardEventArgs` |
| `@onchange`, `@oninput` | `ChangeEventArgs` (`Value`) |
| `@onfocus`, `@onblur` | `FocusEventArgs` |
| `@ondrag`, `@ondrop` | `DragEventArgs` |
| `@on…:preventDefault`, `@on…:stopPropagation` | можно с условием: `="flag"` |

## Подвохи

### Подвох: `Action` не перерисовывает родителя

**Код:** [`Ex04_Notify.razor`](code/Examples/Ex04_Notify.razor)

```razor
<button id="action" @onclick="() => OnAction?.Invoke()">Action</button>
<button id="callback" @onclick="() => OnCallback.InvokeAsync()">EventCallback</button>
```

Родитель увеличивает счётчики `actions` и `callbacks`. После клика по первой кнопке он показывает:

```text
actions=0 callbacks=0
```

Значение изменилось, но перерисовался только ребёнок. После клика по второй:

```text
actions=1 callbacks=1
```

### Подвох: `async void` не дожидаются

```csharp
private async void Bad() { s = "b"; await Gate.Task; s = "c"; }
```

После завершения `Gate` на экране остаётся `b`: фреймворк не получил `Task` и не знает, когда перерисовать. Исключение из такого метода к тому же не попадёт в обычную обработку ошибок компонента. Возвращайте `Task`.

### Подвох: `StateHasChanged` из чужого потока

```text
InvalidOperationException: The current thread is not associated with the Dispatcher. Use InvokeAsync() to switch execution to the Dispatcher when triggering rendering or component state.
```

**Код:** [`Ex08_Inbox.razor`](code/Examples/Ex08_Inbox.razor), [`Notifier.cs`](code/Examples/Notifier.cs)

```csharp
private void OnMessage(string text) => _ = InvokeAsync(() =>
{
    last = text;
    StateHasChanged();
});

public void Dispose() => Notifier.Message -= OnMessage;
```

Отписка в `Dispose` обязательна: иначе долгоживущий сервис удерживает компонент в памяти.

### Подвох: непригодный ввод молча отбрасывается

`@bind` на `int` при вводе `abc` оставляет прежнее значение и не сообщает об ошибке. Для сообщений пользователю нужны формы и валидация.

## Компромиссы и альтернативы

- **`@bind:after` или `@bind:set`.** `after` проще, когда значение не меняется; `set` — когда его надо преобразовать или передать родителю.
- **`EventCallback` или `Action`.** Для параметров компонентов — `EventCallback`; `Action` годится для кода, которому перерисовка не нужна.
- **Привязка или JavaScript.** Очень частые события (перетаскивание, прокрутка) в Interactive Server дешевле обработать в JS и сообщить .NET только итог.

## Вопросы с собеседований

**1. Чем `@bind` отличается от `value="@x"`?**

<details><summary>Ответ</summary>

`value` только выводит значение; `@bind` ещё и записывает ввод обратно с преобразованием типа.

</details>

**2. Когда срабатывает `@bind` по умолчанию?**

<details><summary>Ответ</summary>

На `change`: при потере фокуса или Enter.

</details>

**3. Как сделать свой компонент пригодным для `@bind-Value`?**

<details><summary>Ответ</summary>

Параметр `Value` и параметр `EventCallback<T> ValueChanged`.

</details>

**4. Зачем нужен `EventCallback`, если есть делегаты?**

<details><summary>Ответ</summary>

Он уведомляет получателя о возможном изменении состояния (перерисовка) и одинаково принимает синхронные и асинхронные обработчики.

</details>

**5. Когда Blazor перерисовывает компонент после async-обработчика?**

<details><summary>Ответ</summary>

На первом незавершённом `await` и после завершения задачи. Промежуточные — только по `StateHasChanged`.

</details>

**6. Почему `async void` опасен?**

<details><summary>Ответ</summary>

Его нельзя дождаться: нет финальной отрисовки, исключения идут мимо обработки ошибок компонента.

</details>

**7. Что делает `InvokeAsync`?**

<details><summary>Ответ</summary>

Выполняет делегат на диспетчере рендерера. Нужен, когда обновление приходит от таймера, сервиса или другого потока.

</details>

**8. Выполняются ли два обработчика одновременно?**

<details><summary>Ответ</summary>

Параллельно — нет: диспетчер однопоточный. Но на `await` второй обработчик может начаться, пока первый не закончен.

</details>

**9. Как отменить отправку или переход по ссылке?**

<details><summary>Ответ</summary>

`@onclick:preventDefault` (или для другого события), при необходимости с условием.

</details>

**10. Почему `oninput` может быть проблемой?**

<details><summary>Ответ</summary>

В Interactive Server каждое нажатие — сообщение по сети и перерисовка; при задержке ввод ощущается медленным.

</details>

## Шпаргалка

| Задача | Код |
|---|---|
| Поле ввода | `<input @bind="x" />` |
| На каждый ввод | `@bind:event="oninput"` |
| Код после ввода | `@bind:after="M"` |
| Преобразовать | `@bind:get="x" @bind:set="M"` |
| Ребёнок ↔ родитель | `@bind-Value` |
| Из другого потока | `InvokeAsync(StateHasChanged)` |

## Связанные материалы

- Обзор трека: [Blazor](../../overview.ru.md)
- [C#: конкурентность](../../../csharp/modules/18-concurrency/overview.ru.md)

## Источники

- [Event handling](https://learn.microsoft.com/aspnet/core/blazor/components/event-handling?view=aspnetcore-11.0)
- [Synchronization context](https://learn.microsoft.com/aspnet/core/blazor/components/synchronization-context?view=aspnetcore-11.0)
- [Data binding](https://learn.microsoft.com/aspnet/core/blazor/components/data-binding?view=aspnetcore-11.0)
