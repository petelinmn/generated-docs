---
title: "Потоки и асинхронность: продвинутая теория"
lang: ru
track: winforms
kind: module
doc: advanced
slug: 10-threading-and-async
part: 2
tags: [winforms, threading, async-await, invokeasync, progress, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Потоки и асинхронность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Прогресс и отмена

`Progress<T>`, созданный в UI-потоке, вызывает свой делегат тоже в нём. Отмена кооперативна: работа сама проверяет `CancellationToken`.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private CancellationTokenSource? _import;

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(260, 90);
        var bar = new ProgressBar { Location = new Point(12, 12), Width = 236, Maximum = 10 };
        var start = new Button { Location = new Point(12, 46), Text = "Import" };
        var cancel = new Button { Location = new Point(100, 46), Text = "Cancel", Enabled = false };
        Controls.AddRange(bar, start, cancel);

        start.Click += async (_, _) =>
        {
            start.Enabled = false;
            cancel.Enabled = true;
            using var source = _import = new CancellationTokenSource();
            var progress = new Progress<int>(done => bar.Value = done);
            try
            {
                await Task.Run(() => Import(progress, source.Token), source.Token);
                Console.WriteLine("import finished");
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"import cancelled, progress between 1 and 9: {bar.Value is > 0 and < 10}");
            }
            finally
            {
                _import = null;
                start.Enabled = true;
                cancel.Enabled = false;
            }
        };
        cancel.Click += (_, _) => _import?.Cancel();

        Shown += async (_, _) =>
        {
            start.PerformClick();
            Console.WriteLine($"click returned, start enabled={start.Enabled}");
            await Task.Delay(350);
            cancel.PerformClick();
        };
    }

    private static void Import(IProgress<int> progress, CancellationToken token)
    {
        for (var i = 1; i <= 10; i++)
        {
            token.ThrowIfCancellationRequested();
            Thread.Sleep(100);
            progress.Report(i);
        }
    }
}
```

```text
click returned, start enabled=False
import cancelled, progress between 1 and 9: True
```

- `PerformClick` вернулся, не дожидаясь импорта: обработчик `async void` отдал управление на первом `await`.
- `finally` возвращает кнопки в исходное состояние при любом исходе.
- `Import` не знает о форме: получает `IProgress<int>` и токен.

## Взаимная блокировка

Если UI-поток ждёт задачу синхронно, а продолжению этой задачи нужен UI-поток, оба ждут друг друга.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";

        Shown += async (_, _) =>
        {
            var task = LoadAsync();
            var finished = task.Wait(1000); // blocks the UI thread
            Console.WriteLine($"Wait on the UI thread finished: {finished}");
            Console.WriteLine($"awaited: {await task}");

            var safe = LibraryLoadAsync();
            Console.WriteLine($"ConfigureAwait(false), Wait finished: {safe.Wait(1000)}");

            try
            {
                await FailAsync();
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine($"caught: {e.Message}");
            }
        };
    }

    private static async Task<int> LoadAsync()
    {
        await Task.Delay(100); // the continuation needs the UI thread
        return 7;
    }

    private static async Task<int> LibraryLoadAsync()
    {
        await Task.Delay(100).ConfigureAwait(false);
        return 7;
    }

    private static async Task FailAsync()
    {
        await Task.Delay(10);
        throw new InvalidOperationException("no connection");
    }
}
```

```text
Wait on the UI thread finished: False
awaited: 7
ConfigureAwait(false), Wait finished: True
caught: no connection
```

- `Wait` на 1000 мс не дождался задачи в 100 мс: продолжение стояло в очереди занятого потока. Без таймаута приложение зависло бы навсегда.
- С `ConfigureAwait(false)` продолжение идёт в пуле, поэтому `Wait` завершился. Это защита для библиотек, а не оправдание `Wait` в приложении.
- Исключение из `await` ловится обычным `catch`.

## Лучшие практики

- `async void` — только обработчики, тело в `try`.
- Остальные методы возвращают `Task`.
- При закрытии формы отменяют идущую работу.
- Частые обновления прогресса прореживают.

## Частые ошибки

- ❌ `ConfigureAwait(false)` в обработчике и обращение к элементу после него.
- ❌ Обновление элемента после закрытия формы.
- ❌ `Task.Run` вокруг каждого асинхронного вызова.

## Сравнение с другими треками

В WPF ту же роль играет `Dispatcher` (`InvokeAsync`), в WinForms — методы самого элемента. `await` ведёт себя одинаково.

## Связанные материалы

- [05 · Окна и диалоги](../05-forms-and-dialogs/advanced.ru.md)

## Источники

- [Progress](https://learn.microsoft.com/en-us/dotnet/api/system.progress-1)
- [Cancellation](https://learn.microsoft.com/en-us/dotnet/standard/threading/cancellation-in-managed-threads)
