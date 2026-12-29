---
title: "Потоки и асинхронность: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 10-threading-and-async
part: 2
tags: [winforms, threading, async-await, invokeasync, progress, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Потоки и асинхронность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как await возвращается в UI-поток

WinForms устанавливает в UI-потоке `WindowsFormsSynchronizationContext`. `await` запоминает его и отправляет продолжение обратно через `Post`, который внутри использует тот же механизм сообщений окна, что и `BeginInvoke`.

```mermaid
flowchart LR
    T["task completes"] --> P["SynchronizationContext.Post"] --> Q["message queue"] --> L["message loop"] --> C["continuation"]
```

## Справочник

| Способ | Ждёт выполнения | Замечание |
|---|---|---|
| `Invoke` | да, блокируя вызывающий поток | опасно, если UI-поток ждёт этот поток |
| `BeginInvoke` | нет | исключения уходят в `ThreadException` |
| `InvokeAsync(Action)` | через `await` | .NET 9 |
| `InvokeAsync(Func<CancellationToken, ValueTask>)` | через `await` | для асинхронного делегата |
| `SynchronizationContext.Post` | нет | не зависит от конкретного элемента |

## Подвохи

1. Без отладчика межпоточное обращение может не бросить исключение.
2. `InvokeAsync` с делегатом, возвращающим `Task`, но без перегрузки с токеном, не дождётся его — анализатор `WFO2001`.
3. До создания дескриптора `InvokeRequired` равен `False` даже из чужого потока.
4. `Invoke` из фона и `Wait` в UI-потоке — взаимная блокировка.
5. Обращение к освобождённой форме после `await` — `ObjectDisposedException`.
6. Обработчик `async void` не даёт вызывающему узнать о завершении.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| `IProgress<T>` | работа не знает об интерфейсе | только в одну сторону |
| `InvokeAsync` | любое действие, можно ждать | работа зависит от элемента |
| `DoEvents` | нет правки структуры кода | повторный вход в обработчики; не применять |

## Чек-лист code review

- Нет `.Result`, `.Wait()`, `DoEvents`.
- `async void` только в обработчиках и с `try`.
- Кнопка защищена от повторного запуска.
- Есть отмена при закрытии.
- Фоновый код не трогает элементы напрямую.

## Вопросы с собеседований

**1. Почему элементы нельзя менять из другого потока?**

<details><summary>Ответ</summary>

Окно принадлежит потоку, который его создал; элементы не потокобезопасны.

</details>

**2. Где выполняется код после `await` в обработчике?**

<details><summary>Ответ</summary>

В UI-потоке.

</details>

**3. `Invoke` против `BeginInvoke`?**

<details><summary>Ответ</summary>

Первый ждёт, второй только ставит в очередь.

</details>

**4. Почему `.Result` вешает приложение?**

<details><summary>Ответ</summary>

Продолжению нужен поток, который занят ожиданием.

</details>

**5. Что делает `ConfigureAwait(false)`?**

<details><summary>Ответ</summary>

Не возвращает продолжение в захваченный контекст.

</details>

**6. Подвох: нужен ли `Task.Run` для `HttpClient.GetAsync`?**

<details><summary>Ответ</summary>

Нет, операция уже асинхронна.

</details>

**7. Как отменить фоновую работу?**

<details><summary>Ответ</summary>

`CancellationTokenSource.Cancel` + `ThrowIfCancellationRequested`.

</details>

**8. Почему `Progress<T>` безопасен для интерфейса?**

<details><summary>Ответ</summary>

Захватывает контекст в конструкторе.

</details>

**9. Подвох: `InvokeRequired` вернул `False` в фоновом потоке. Возможно ли?**

<details><summary>Ответ</summary>

Да, если дескриптор ещё не создан.

</details>

**10. Что не так с `DoEvents`?**

<details><summary>Ответ</summary>

Обработчики выполняются повторно посреди другого обработчика.

</details>

## Шпаргалка

```text
x = await Task.Run(Compute);
await control.InvokeAsync(() => ...);
var p = new Progress<int>(v => bar.Value = v);   // create on the UI thread
```

## Связанные материалы

- [01 · Первое приложение](../01-first-app/expert.ru.md)

## Источники

- [WindowsFormsSynchronizationContext](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.windowsformssynchronizationcontext)
- [WFO2001](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/compiler-messages/wfo2001)
