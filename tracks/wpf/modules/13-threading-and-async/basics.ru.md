---
title: "Потоки и async: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 13-threading-and-async
part: 2
tags: [wpf, dispatcher, async-await, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Потоки и async: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Первое приложение](../01-first-app/basics.ru.md), [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

**OrderDesk** загружает заказы несколько секунд. Если делать это в обработчике напрямую, окно замирает: не перетаскивается, не перерисовывается. Нужно ждать без блокировки, показывать ход и позволять отменить.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## Один UI-поток

У окна есть **UI-поток** и **диспетчер** (`Dispatcher`) — очередь задач этого потока: нажатия, перерисовка, ваши обработчики выполняются по одной. Как единственный кассир: пока он считает чужую выручку, очередь стоит. Элементы можно трогать только из их потока.

```mermaid
flowchart LR
    Q["Dispatcher queue:<br>input, render, handlers"] --> U["UI thread"]
    W["thread pool"] -->|InvokeAsync| Q
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="8">
        <TextBlock x:Name="Status" Text="idle" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Threading;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += async (_, _) =>
        {
            Log("start");
            await Task.Delay(50);
            Log("after await");
            await Task.Delay(50).ConfigureAwait(false);
            Log("after ConfigureAwait(false)");
            try
            {
                Status.Text = "done";
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine($"  {e.GetType().Name}");
            }
            await Dispatcher.InvokeAsync(() => Status.Text = "done");
            await Dispatcher.InvokeAsync(() => Log($"Status={Status.Text}"));
        };
    }

    private void Log(string step) =>
        Console.WriteLine($"{step}: UI thread = {Dispatcher.CheckAccess()}");
}
```

```text
start: UI thread = True
after await: UI thread = True
after ConfigureAwait(false): UI thread = False
  InvalidOperationException
Status=done: UI thread = True
```

- После обычного `await` выполнение вернулось в UI-поток.
- `ConfigureAwait(false)` просит не возвращаться: следующая строка работает в пуле, и обращение к `TextBlock` бросает `InvalidOperationException`.
- `Dispatcher.InvokeAsync` ставит действие в очередь UI-потока.

## Прогресс и отмена

`Progress<T>` запоминает поток, где создан, и вызывает обработчик в нём. `CancellationTokenSource` отменяет ожидание.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="8">
        <ProgressBar x:Name="Bar" Height="12" Maximum="100" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += async (_, _) =>
        {
            var progress = new Progress<int>(p => Bar.Value = p);
            Console.WriteLine($"loaded {await LoadAsync(progress, CancellationToken.None)} orders, bar={Bar.Value}");

            using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(120));
            try
            {
                await LoadAsync(progress, cts.Token);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"canceled, bar below 100: {Bar.Value < 100}");
            }
        };
    }

    private static async Task<int> LoadAsync(IProgress<int> progress, CancellationToken token)
    {
        for (var i = 1; i <= 5; i++)
        {
            await Task.Delay(50, token);
            progress.Report(i * 20);
        }
        await Task.Yield();
        return 5;
    }
}
```

```text
loaded 5 orders, bar=100
canceled, bar below 100: True
```

Отмена — это `OperationCanceledException`, а не ошибка: его ловят отдельно и не показывают пользователю как сбой. Тяжёлые **вычисления** уносят с UI-потока через `await Task.Run(…)`; для ввода-вывода с асинхронным API `Task.Run` не нужен.

## Когда использовать

| Работа | Средство |
|---|---|
| запрос к сети, базе, файлу | `await` асинхронного метода |
| долгий расчёт | `await Task.Run` |
| обновить UI из чужого потока | `Dispatcher.InvokeAsync` |
| повторять на UI-потоке | `DispatcherTimer` |

## Попробуйте сами

<details><summary>Заменить <code>Task.Delay(50, token)</code> на <code>Thread.Sleep(50)</code>. Что увидит пользователь?</summary>

Окно замирает на время загрузки, индикатор не перерисовывается, отмена по кнопке не сработала бы.

</details>

<details><summary>Зачем <code>try/catch</code> внутри <code>async void</code>-обработчика?</summary>

Исключение из `async void` уходит в `DispatcherUnhandledException` и без обработки роняет приложение.

</details>

## Ошибки новичка

- ❌ `.Result` или `.Wait()` в обработчике → ✅ `await`.
- ❌ `ConfigureAwait(false)` в коде окна → ✅ обычный `await`.
- ❌ Кнопка «Загрузить» активна во время загрузки → ✅ отключать её или использовать асинхронную команду.

## Итоги

- UI живёт в одном потоке с очередью диспетчера.
- `await` не блокирует и возвращает в UI-поток.
- `Progress<T>` и `CancellationToken` — ход и отмена.
- Из чужого потока — только через диспетчер.

**Дальше:** диалоги, окна и навигация — [14 · Окна и диалоги](../14-windows-navigation-dialogs/basics.ru.md).

## Связанные материалы

- [Windows Forms: потоки и асинхронность](../../../winforms/modules/10-threading-and-async/basics.ru.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Threading model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model)
- [Progress&lt;T&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.progress-1)
