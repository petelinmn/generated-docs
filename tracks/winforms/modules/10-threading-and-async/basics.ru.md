---
title: "Потоки и асинхронность: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 10-threading-and-async
part: 2
tags: [winforms, threading, async-await, invokeasync, progress, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Потоки и асинхронность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Первое приложение](../01-first-app/basics.ru.md), [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

**OrderDesk** считает итоги по тысячам заказов и загружает их с сервера. Пока обработчик работает, окно не перерисовывается и помечается «Не отвечает». Из [первого модуля](../01-first-app/basics.ru.md) известно почему: все события обрабатывает один поток. После модуля можно выполнять долгую работу, не замораживая окно, и безопасно показывать результат.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `Program.cs` остаётся, меняется только `MainForm.cs`.

## Два потока

**UI-поток** крутит цикл сообщений и единственный имеет право менять элементы. **Поток пула** — рабочий поток из общего набора .NET; `Task.Run` отдаёт ему вычисление. `await` отпускает UI-поток на время ожидания и затем продолжает метод снова в нём.

```mermaid
sequenceDiagram
    participant UI as UI thread
    participant P as pool thread
    UI->>P: await Task.Run(work)
    Note over UI: handles clicks and painting
    P-->>UI: result
    UI->>UI: update controls
```

Как официант: отдал заказ на кухню и обслуживает другие столы, а не стоит у плиты.

## Пример

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var status = new Label { AutoSize = true, Location = new Point(12, 12) };
        Controls.Add(status);
        var ui = Environment.CurrentManagedThreadId;
        string Where() => Environment.CurrentManagedThreadId == ui ? "UI thread" : "pool thread";

        Shown += async (_, _) =>
        {
            var ticks = 0;
            using var timer = new System.Windows.Forms.Timer { Interval = 50 };
            timer.Tick += (_, _) => ticks++;
            timer.Start();

            Console.WriteLine($"before: {Where()}");
            var total = await Task.Run(() =>
            {
                Console.WriteLine($"work: {Where()}");
                Thread.Sleep(500);
                return 42;
            });
            status.Text = $"Total: {total}";
            Console.WriteLine($"after: {Where()}, {status.Text}");
            Console.WriteLine($"timer ticked during work: {ticks > 3}");

            await Task.Run(async () =>
            {
                await status.InvokeAsync(() =>
                {
                    status.Text = "from a background task";
                    Console.WriteLine($"InvokeAsync: {Where()}, InvokeRequired={status.InvokeRequired}");
                });
                Console.WriteLine($"InvokeRequired in the task: {status.InvokeRequired}");
            });
        };
    }
}
```

```text
before: UI thread
work: pool thread
after: UI thread, Total: 42
timer ticked during work: True
InvokeAsync: UI thread, InvokeRequired=False
InvokeRequired in the task: True
```

- Код до и после `await` выполняется в UI-потоке, тело `Task.Run` — в пуле.
- Таймер тикал во время работы: цикл сообщений был свободен.
- Из фоновой задачи менять элемент напрямую нельзя. `InvokeAsync` (с .NET 9) ставит делегат в очередь UI-потока, и его можно ждать.
- `InvokeRequired` отвечает, нужно ли переходить в UI-поток из текущего.

## Что выбрать

| Работа | Как |
|---|---|
| запрос по сети, чтение файла, база | `await` асинхронного метода, без `Task.Run` |
| тяжёлый расчёт | `await Task.Run(...)` |
| сообщение из фонового потока | `InvokeAsync` или `IProgress<T>` |
| периодическое действие на форме | `System.Windows.Forms.Timer` |

## Когда использовать

| Способ | Подходит | Не подходит |
|---|---|---|
| `async`/`await` | новый код | — |
| `BackgroundWorker` | поддержка старого кода | новый код |
| `new Thread` | долгоживущий поток со своим режимом | обычная фоновая операция |

## Попробуйте сами

<details><summary>Заменить <code>await Task.Run(...)</code> на прямой вызов с <code>Thread.Sleep(500)</code>. Что напечатает строка про таймер?</summary>

<code>False</code>: поток занят и тики не обрабатываются.

</details>

<details><summary>Присвоить <code>status.Text</code> прямо внутри <code>Task.Run</code>. Что будет под отладчиком?</summary>

<code>InvalidOperationException</code> о межпоточной операции. Без отладчика проверка по умолчанию выключена, и ошибка проявится непредсказуемо.

</details>

## Ошибки новичка

- ❌ `Application.DoEvents()` в цикле → ✅ `await`.
- ❌ `.Result` или `.Wait()` в обработчике → ✅ `await`.
- ❌ Повторный щелчок запускает вторую загрузку → ✅ отключить кнопку на время работы.

## Итоги

- Элементы меняет только UI-поток.
- `await` не блокирует его и возвращает в него.
- `Task.Run` — для вычислений.
- Из фона — `InvokeAsync`.

**Дальше:** блок из кнопок и числа повторяется на нескольких формах. Как оформить его своим элементом — [11 · Свои элементы управления](../11-custom-controls/basics.ru.md).

## Связанные материалы

- [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)
- [WPF: потоки и Dispatcher](../../../wpf/modules/13-threading-and-async/basics.ru.md)

## Источники

- [Thread-safe calls to controls](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/how-to-make-thread-safe-calls)
- [Control.InvokeAsync](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.invokeasync)
