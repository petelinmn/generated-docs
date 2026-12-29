---
title: "Первое приложение: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 01-first-app
part: 1
tags: [wpf, application-lifecycle, window, dispatcher, ui-thread]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Первое приложение: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Что генерирует сборка

Из `App.xaml` компилятор разметки создаёт в `obj/.../App.g.cs` точку входа:

```csharp
[System.STAThreadAttribute()]
public static void Main() {
    OrderDesk.App app = new OrderDesk.App();
    app.InitializeComponent();
    app.Run();
}
```

`InitializeComponent` приложения присваивает `StartupUri` и ресурсы. У окна в `MainWindow.g.cs` метод `InitializeComponent` вызывает `Application.LoadComponent(this, uri)`, который читает встроенный в сборку [BAML](../02-xaml/expert.ru.md). Своя точка входа нужна редко (проверки до создания WPF, Generic Host): для этого `App.xaml` переводят из `ApplicationDefinition` в `Page` и пишут `Main` с `[STAThread]` самостоятельно.

## Потоки изнутри

Приложение WPF обычно начинает работу с двумя потоками: **потоком интерфейса** (ввод, обработчики, компоновка) и **потоком отрисовки**, который выводит картинку на экран. Поток отрисовки управляется библиотекой, и код приложения в нём не выполняется.

`Dispatcher.Run` — это цикл сообщений Windows: он берёт сообщения из очереди потока и раздаёт окнам, а между ними выполняет операции диспетчера по приоритетам. `ShowDialog` и `MessageBox.Show` запускают вложенный цикл: вызывающий метод стоит, а окна продолжают получать сообщения.

Почти все объекты WPF наследуются от `DispatcherObject` и привязаны к потоку, в котором созданы. Исключение — **замороженные** объекты `Freezable` (кисти, перья, геометрии): после `Freeze()` они неизменяемы и доступны из любого потока.

### DispatcherPriority

| Приоритет | Для чего |
|---|---|
| `Send` | раньше всех остальных |
| `Normal` | обычные операции |
| `DataBind` | вместе с привязкой данных |
| `Render` | вместе с отрисовкой |
| `Loaded` | после компоновки и отрисовки, перед вводом |
| `Input` | как обработка ввода |
| `Background` | после остальных операций выше |
| `ContextIdle` | когда фоновые операции выполнены |
| `ApplicationIdle` | когда приложение простаивает |
| `SystemIdle` | когда простаивает система |
| `Inactive` | операция в очереди, но не выполняется |

Уровни перечислены от высшего к низшему. `InvokeAsync` ставит операцию в очередь и возвращает `DispatcherOperation`, которую можно ждать через `await`; `Invoke` блокирует вызывающий поток; `BeginInvoke` — прежняя форма асинхронной постановки.

## Подвохи

Все пять проверяются одной программой (проект из [базовой теории](basics.ru.md#подготовка), пустое окно `Width="300" Height="200"`):

```csharp
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        var thawed = new SolidColorBrush(Colors.Red);
        var frozen = new SolidColorBrush(Colors.Red);
        frozen.Freeze();

        await Task.Run(() =>
        {
            Try("frozen brush", () => frozen.Color.ToString());
            Try("unfrozen brush", () => thawed.Color.ToString());
        });

        var done = new TaskCompletionSource();
        var second = new Thread(() =>
        {
            var window = new Window { Title = "Second UI thread", Width = 200, Height = 100, Content = "Printing" };
            window.ContentRendered += (_, _) =>
            {
                Console.WriteLine($"Second window on own dispatcher: {window.Dispatcher != Dispatcher}");
                window.Close();
            };
            window.Closed += (_, _) => window.Dispatcher.InvokeShutdown();
            window.Show();
            Dispatcher.Run();
            done.SetResult();
        });
        second.SetApartmentState(ApartmentState.STA);
        second.Start();
        await done.Task;

        var mta = new Thread(() => Try("window on MTA thread", () => new Window().Title));
        mta.Start();
        mta.Join();

        await Task.Delay(10).ConfigureAwait(false);
        Try("Title after ConfigureAwait(false)", () => Title);
    }

    private static void Try(string name, Func<string> action)
    {
        try
        {
            action();
            Console.WriteLine($"{name}: ok");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"{name}: {ex.GetType().Name}");
        }
    }
}
```

```text
frozen brush: ok
unfrozen brush: InvalidOperationException
Second window on own dispatcher: True
window on MTA thread: InvalidOperationException
Title after ConfigureAwait(false): InvalidOperationException
```

1. Замороженную кисть фоновый поток читает, незамороженную — нет: даже чтение свойства проверяет поток.
2. Второе окно можно запустить на своём потоке интерфейса: поток STA, `Show`, затем `Dispatcher.Run`. Без `InvokeShutdown` цикл не закончится. Обновлять такое окно из главного потока напрямую нельзя.
3. Окно на потоке MTA (в том числе на потоке пула) создать нельзя.
4. После `ConfigureAwait(false)` код обработчика идёт в потоке пула, и обращение к окну падает. В обработчиках этот вызов не нужен.
5. Окно без содержимого не поднимает `ContentRendered`, поэтому у второго окна задано `Content`.

Ещё два подвоха разобраны в [продвинутой теории](advanced.ru.md): невидимое окно держит процесс, а `Shutdown` в `OnStartup` не отменяет `StartupUri`.

## Компромиссы

| Решение | Плюс | Минус |
|---|---|---|
| `StartupUri` | ничего писать не нужно | нельзя передать зависимости в конструктор окна |
| окно в `OnStartup` | DI, проверки до показа | нужно вызвать `Show` самому |
| один поток интерфейса | простой код | тяжёлая компоновка одного окна тормозит все |
| поток на окно | независимые окна | синхронизация вручную, общие объекты только замороженные |

## Code review

Изменение из PR: кнопка импорта заказов и окно журнала. Разметка:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="300" Height="200">
    <StackPanel Margin="16">
        <Button x:Name="ImportButton" Content="Import" Click="OnImportClick" />
        <TextBlock x:Name="StatusText" />
    </StackPanel>
</Window>
```

Код на ревью:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private readonly Window _log = new() { Title = "Import log" };

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnImportClick(object sender, RoutedEventArgs e)
    {
        int count = LoadOrdersAsync().Result;
        StatusText.Text = $"Imported: {count}";
        Console.WriteLine(StatusText.Text);
    }

    private static async Task<int> LoadOrdersAsync()
    {
        await Task.Delay(500);
        return 3;
    }
}
```

При нажатии «Import» окно зависает навсегда.

| Где | Важность | Замечание |
|---|---|---|
| `LoadOrdersAsync().Result` | блокирующая | взаимная блокировка: продолжение ждёт поток, занятый в `.Result` |
| поле `_log` | высокая | окно создано, но не показано и не закрыто: процесс не завершится |
| обработчик | средняя | нет обработки ошибки загрузки; повторное нажатие запустит второй импорт |

Исправленный код:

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

    private async void OnImportClick(object sender, RoutedEventArgs e)
    {
        ImportButton.IsEnabled = false;
        try
        {
            int count = await LoadOrdersAsync();
            StatusText.Text = $"Imported: {count}";
        }
        catch (IOException ex)
        {
            StatusText.Text = $"Import failed: {ex.Message}";
        }
        finally
        {
            ImportButton.IsEnabled = true;
        }

        Console.WriteLine(StatusText.Text);
    }

    private static async Task<int> LoadOrdersAsync()
    {
        await Task.Delay(500);
        return 3;
    }
}
```

```text
Imported: 3
```

## Чек-лист code review

- Нет `.Result`, `.Wait()` и `GetAwaiter().GetResult()` в потоке интерфейса.
- Долгая синхронная работа вынесена в `Task.Run`, элементы меняются только в потоке интерфейса.
- `async void` — только в обработчиках, ожидаемые исключения перехвачены.
- Кнопка долгой операции отключается на время выполнения.
- Окна не создаются заранее «на будущее»; у дочерних задан `Owner`.
- `DispatcherUnhandledException` не гасит все исключения подряд.

## Вопросы с собеседований

**1. Что такое поток интерфейса и почему он один?**

<details><summary>Ответ</summary>

Поток, создавший элементы. Объекты WPF не потокобезопасны и проверяют поток при обращении, что избавляет от блокировок внутри библиотеки.

</details>

**2. Чем Invoke отличается от InvokeAsync?**

<details><summary>Ответ</summary>

`Invoke` блокирует вызывающий поток до выполнения, `InvokeAsync` ставит операцию в очередь и возвращает ожидаемый объект.

</details>

**3. Зачем STAThread?**

<details><summary>Ответ</summary>

WPF опирается на компоненты COM и Windows (буфер обмена, перетаскивание, диалоги), которым нужен однопоточный режим. Без него конструктор окна бросает исключение.

</details>

**4. Подвох: можно ли в WPF иметь два потока интерфейса?**

<details><summary>Ответ</summary>

Да: каждый поток STA со своим `Dispatcher.Run`. Объекты между ними напрямую не передаются, кроме замороженных.

</details>

**5. Что такое ShutdownMode и значение по умолчанию?**

<details><summary>Ответ</summary>

Момент завершения приложения; по умолчанию `OnLastWindowClose`.

</details>

**6. Подвох: все окна закрыты, а процесс жив. Почему?**

<details><summary>Ответ</summary>

Есть созданное, но не показанное окно, действует `OnExplicitShutdown` либо работает не фоновый поток, например второй поток интерфейса.

</details>

**7. Чем Loaded отличается от ContentRendered и от конструктора?**

<details><summary>Ответ</summary>

В конструкторе размеров ещё нет; `Loaded` — элементы построены и измерены; `ContentRendered` — содержимое впервые нарисовано.

</details>

**8. Почему .Result в обработчике приводит к зависанию?**

<details><summary>Ответ</summary>

Продолжение `await` отправляется в контекст потока интерфейса, а он заблокирован ожиданием той же задачи.

</details>

**9. Что ловит DispatcherUnhandledException, а что нет?**

<details><summary>Ответ</summary>

Только исключения в потоке интерфейса. Для фоновых потоков — `AppDomain.UnhandledException`, для забытых задач — `TaskScheduler.UnobservedTaskException`.

</details>

**10. Что такое Freezable?**

<details><summary>Ответ</summary>

Объект, который можно заморозить: он перестаёт меняться, не отслеживает изменения и доступен из любых потоков.

</details>

## Шпаргалка

```text
Startup -> ctor -> SourceInitialized -> Loaded -> ContentRendered -> Closing -> Closed -> Exit
UI update from background: await, Dispatcher.InvokeAsync, IProgress<T>
never .Result / .Wait() on the UI thread
```

## Связанные материалы

- [Многопоточность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)
- [02 · XAML: экспертная теория](../02-xaml/expert.ru.md)

## Источники

- [Threading model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model)
- [DispatcherPriority](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherpriority)
- [Freezable objects overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/freezable-objects-overview)
