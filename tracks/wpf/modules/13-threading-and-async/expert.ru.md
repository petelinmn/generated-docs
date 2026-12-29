---
title: "Потоки и async: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 13-threading-and-async
part: 2
tags: [wpf, dispatcher, async-await, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Потоки и async: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Цикл диспетчера

`Application.Run` запускает цикл сообщений Windows через диспетчер. `Dispatcher` привязан к потоку; любой `DispatcherObject` помнит свой и проверяет обращения (`VerifyAccess`). `DispatcherSynchronizationContext` — то, что захватывает `await`: продолжение ставится в очередь диспетчера.

```mermaid
sequenceDiagram
    participant UI as UI thread
    participant IO as I/O
    UI->>IO: start operation
    UI-->>UI: handler returns, queue continues
    IO-->>UI: completion posts continuation
    UI->>UI: continuation runs
```

Второе окно можно запустить в своём STA-потоке со своим диспетчером, но его элементы нельзя делить с первым; замороженные [`Freezable`](../07-dependency-properties/advanced.ru.md) — можно.

## Справочник

| API | Назначение |
|---|---|
| `Dispatcher.CheckAccess` / `VerifyAccess` | am I on the owner thread |
| `InvokeAsync(action, priority)` | queue and await |
| `Invoke` | queue and block the caller |
| `BeginInvoke` | queue, older style |
| `Dispatcher.Yield(priority)` | let higher priority work run |
| `DispatcherUnhandledException` | unhandled UI exceptions |

Приоритеты от высокого к низкому: `Send`, `Normal`, `DataBind`, `Render`, `Loaded`, `Input`, `Background`, `ContextIdle`, `ApplicationIdle`, `SystemIdle`.

Привязки сами переносят в UI-поток уведомления `INotifyPropertyChanged` из фона, а изменения коллекций — нет.

## Подвохи

1. `.Result` в UI-потоке блокирует приложение.
2. `async void` не дождаться и не поймать снаружи.
3. `Progress<T>`, созданный в фоне, вызывает обработчик в фоне.
4. `Progress<T>.Report` асинхронен: обработчик выполнится позже.
5. `Task.Run` внутри не должен трогать элементы.
6. Приоритет `Send` обгоняет ввод и может «заморозить» UI при частых вызовах.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| `await` | simple, returns to UI | needs async all the way |
| `Task.Run` | разгружает UI | переключения, копии данных |
| `Dispatcher.Invoke` | gets a result now | deadlock risk |

## Чек-лист code review

- Нет `.Result` и `.Wait()` в UI-коде.
- `async void` только в обработчиках, с `try/catch`.
- Есть отмена долгих операций.
- Повторный запуск запрещён или отменяет прежний.
- Элементы не трогаются из фона.
- Таймеры и подписки останавливаются.

## Вопросы с собеседований

**1. Почему UI однопоточный?**

<details><summary>Ответ</summary>

Элементы не потокобезопасны; доступ идёт через очередь диспетчера.

</details>

**2. Что делает `await` в UI-потоке?**

<details><summary>Ответ</summary>

Отдаёт поток и ставит продолжение в диспетчер.

</details>

**3. `Invoke` и `InvokeAsync`?**

<details><summary>Ответ</summary>

Первый блокирует вызывающего.

</details>

**4. Подвох: почему `.Result` вешает приложение?**

<details><summary>Ответ</summary>

Продолжению нужен заблокированный поток.

</details>

**5. Когда нужен `Task.Run`?**

<details><summary>Ответ</summary>

Для нагрузки на процессор.

</details>

**6. Как показывать прогресс?**

<details><summary>Ответ</summary>

`IProgress<T>`, созданный в UI-потоке.

</details>

**7. Что такое приоритет диспетчера?**

<details><summary>Ответ</summary>

Порядок выполнения задач очереди.

</details>

**8. Чем `DispatcherTimer` отличается от `System.Timers.Timer`?**

<details><summary>Ответ</summary>

Тикает в UI-потоке через очередь.

</details>

**9. Где ловить необработанные исключения UI?**

<details><summary>Ответ</summary>

`Application.DispatcherUnhandledException`.

</details>

**10. Подвох: можно ли менять свойство view model из фона?**

<details><summary>Ответ</summary>

Скалярное — привязка перенесёт уведомление; коллекцию — нет.

</details>

## Шпаргалка

```text
await io; await Task.Run(cpu); Dispatcher.InvokeAsync(ui)
never .Result on UI; CancellationTokenSource; IProgress<T>
```

## Связанные материалы

- [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Dispatcher](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcher)
- [DispatcherSynchronizationContext](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatchersynchronizationcontext)
