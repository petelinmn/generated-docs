---
title: "Первое приложение: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 01-first-app
part: 1
tags: [wpf, application-lifecycle, window, dispatcher, ui-thread]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Первое приложение: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры используют проект `OrderDesk` из [базовой теории](basics.ru.md#подготовка).

## Необработанные исключения

Исключение, вылетевшее из обработчика в потоке интерфейса, завершает приложение. Событие `Application.DispatcherUnhandledException` даёт последний шанс записать его в журнал и решить, можно ли продолжать: для этого служит `e.Handled`.

`App.xaml` — из шаблона (`StartupUri="MainWindow.xaml"`). `App.xaml.cs`:

```csharp
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace OrderDesk;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandled;
    }

    private void OnUnhandled(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Console.WriteLine($"Unhandled on UI thread: {e.Exception.Message}");
        e.Handled = e.Exception is InvalidDataException;
    }
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="300" Height="200">
    <StackPanel Margin="16">
        <Button Content="Bad data" Click="OnBadDataClick" />
        <Button Content="Bug" Click="OnBugClick" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.IO;
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnBadDataClick(object sender, RoutedEventArgs e) =>
        throw new InvalidDataException("order line has no price");

    private void OnBugClick(object sender, RoutedEventArgs e) =>
        throw new NullReferenceException("order was not loaded");
}
```

Нажать «Bad data» дважды, потом «Bug»:

```text
Unhandled on UI thread: order line has no price
Unhandled on UI thread: order line has no price
Unhandled on UI thread: order was not loaded
```

После третьего сообщения процесс завершается с необработанным `NullReferenceException`: `Handled` остался `false`.

Обратите внимание на `using System.IO`: в проекте WPF это пространство имён не входит в неявные `using`, в отличие от консольного приложения.

Событие видит только исключения потока интерфейса. Для остальных есть `AppDomain.CurrentDomain.UnhandledException` (записать перед падением) и `TaskScheduler.UnobservedTaskException` (задачи, исключения которых никто не прочитал). Исключение из `async void` обработчика тоже попадает в `DispatcherUnhandledException`: `async void` возвращает его в контекст синхронизации потока интерфейса.

## Отмена закрытия

`Closing` получает `CancelEventArgs`. Это место для вопроса о несохранённых изменениях.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="300" Height="200" Closing="OnClosing">
    <Button Content="Edit order" Margin="16" Click="OnEditClick" />
</Window>
```

`MainWindow.xaml.cs` (`App.xaml.cs` снова пустой):

```csharp
using System.ComponentModel;
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private bool _hasUnsavedChanges;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnEditClick(object sender, RoutedEventArgs e) => _hasUnsavedChanges = true;

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (!_hasUnsavedChanges)
        {
            return;
        }

        Console.WriteLine("Closing cancelled: unsaved changes");
        e.Cancel = true;
        _hasUnsavedChanges = false; // the second attempt closes the window
    }
}
```

После «Edit order» первая попытка закрыть окно отменяется:

```text
Closing cancelled: unsaved changes
```

В настоящем приложении вместо сброса флага показывают `MessageBox.Show(this, ..., MessageBoxButton.YesNoCancel)`. `await` перед установкой `e.Cancel` не работает: обработчик вернётся раньше ответа, и окно закроется. Поэтому для асинхронного сохранения сначала отменяют закрытие, затем сохраняют и вызывают `Close()` повторно.

## Невидимое окно не даёт завершиться

`OnLastWindowClose` считает все созданные окна, в том числе ни разу не показанные.

```csharp
using System.Windows;
using System.Windows.Threading;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private readonly Window _preview = new() { Title = "Preview" }; // created, never shown

    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Closed += (_, _) => Console.WriteLine($"Main closed, windows left: {Application.Current.Windows.Count}");
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Dispatcher.InvokeAsync(() => Console.WriteLine("Background"), DispatcherPriority.Background);
        Dispatcher.InvokeAsync(() => Console.WriteLine("Normal"), DispatcherPriority.Normal);
        Dispatcher.InvokeAsync(() => Console.WriteLine("Render"), DispatcherPriority.Render);
        Console.WriteLine("Loaded handler finished");
    }
}
```

`MainWindow.xaml` — пустое окно с `Title="Order desk" Width="300" Height="200"`. Вывод после закрытия окна:

```text
Loaded handler finished
Normal
Render
Background
Main closed, windows left: 1
```

Процесс при этом не завершается: осталось окно `_preview`. Лечится созданием окна перед показом, вызовом `Close()` или режимом `OnMainWindowClose`.

## Приоритеты диспетчера

Тот же вывод показывает порядок очереди: задания поставлены как `Background`, `Normal`, `Render`, а выполнены в порядке приоритета — `Normal`, `Render`, `Background`, и все после возврата из обработчика. Полный список уровней — в [экспертной теории](expert.ru.md#dispatcherpriority). Приоритет `Background` удобен для работы, которую нужно сделать после отрисовки и обработки ввода.

## Взаимная блокировка на `.Result` и `.Wait`

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            Task<int> task = CountOrdersAsync();
            bool finished = task.Wait(TimeSpan.FromSeconds(2)); // blocks the UI thread
            Console.WriteLine($"Finished while blocking: {finished}");
        };
    }

    private static async Task<int> CountOrdersAsync()
    {
        await Task.Delay(100); // the continuation is posted to the UI thread
        return 3;
    }
}
```

```text
Finished while blocking: False
```

Задача длится 100 мс, но не завершается и за две секунды: её продолжение ждёт в очереди диспетчера, а поток, который должен его выполнить, стоит в `Wait`. Без ограничения по времени приложение зависло бы навсегда. Решения: `await` до самого обработчика; в библиотечном коде — `ConfigureAwait(false)` (см. [async/await](../../../csharp/modules/10-async-await/advanced.ru.md)).

## Один экземпляр и аргументы командной строки

Именованный `Mutex` позволяет запретить второй запуск. `App.xaml` — без `StartupUri`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class App : Application
{
    private Mutex? _instanceLock;

    protected override void OnStartup(StartupEventArgs e)
    {
        _instanceLock = new Mutex(initiallyOwned: true, @"Local\OrderDesk.SingleInstance", out bool isFirst);
        if (!isFirst)
        {
            Console.WriteLine("Already running, exiting");
            Shutdown(1);
            return;
        }

        string customer = e.Args.Length > 0 ? e.Args[0] : "(any)";
        Console.WriteLine($"Started, customer filter: {customer}");
        base.OnStartup(e);
        new MainWindow().Show();
    }
}
```

`MainWindow.xaml.cs` печатает `MainWindow created` после `InitializeComponent()`. Запуск `dotnet run -- Anna` и второй экземпляр из другого терминала:

```text
Started, customer filter: Anna
MainWindow created
```

```text
Already running, exiting
```

Окно создаётся в коде намеренно. Если оставить `StartupUri`, второй экземпляр после `Shutdown(1)` всё равно успеет создать главное окно: `Shutdown` лишь ставит завершение в очередь, а навигация по `StartupUri` идёт после `Startup`.

## Лучшие практики

- Держите code-behind тонким: чтение полей и вызов сервисов, без бизнес-правил.
- Подключайте журнал необработанных исключений в начале `OnStartup`.
- `async void` — только для обработчиков событий, и с `try`/`catch` для ожидаемых ошибок.
- На время долгой операции отключайте кнопку, которая её запускает: пока идёт `await`, окно принимает нажатия.

## Частые ошибки

- ❌ `e.Handled = true` для любого исключения → ✅ только для тех, после которых состояние приложения заведомо цело.
- ❌ `Dispatcher.Invoke` из фоновой задачи, которую поток интерфейса ждёт через `.Wait()` → ✅ это та же взаимная блокировка; используйте `await`.
- ❌ `Environment.Exit` вместо `Shutdown` → ✅ `Shutdown` поднимает `Exit` и закрывает окна штатно.

## Сравнение с другими треками

В [Unity](../../../unity/modules/03-scripting-and-lifecycle/basics.ru.md) код вызывает движок каждый кадр, в WPF код выполняется только в ответ на событие. В [JavaScript](../../../javascript/overview.ru.md) очередь задач и один поток устроены похоже на диспетчер.

## Связанные материалы

- [async/await: продвинутая теория](../../../csharp/modules/10-async-await/advanced.ru.md)
- [02 · XAML](../02-xaml/advanced.ru.md)

## Источники

- [Application.DispatcherUnhandledException](https://learn.microsoft.com/en-us/dotnet/api/system.windows.application.dispatcherunhandledexception)
- [Window.Closing](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window.closing)
- [Threading model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model)
