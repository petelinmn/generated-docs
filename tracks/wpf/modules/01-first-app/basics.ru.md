---
title: "Первое приложение: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 01-first-app
part: 1
tags: [wpf, application-lifecycle, window, dispatcher, ui-thread]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Первое приложение: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [ООП в C#](../../../csharp/modules/04-oop-basics/basics.ru.md), [события и лямбды](../../../csharp/modules/09-delegates-events-lambdas/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Консольная программа выполняется сверху вниз и завершается. Настольное приложение устроено иначе: оно показывает окно и ждёт, пока пользователь что-то сделает. В этом модуле разбирается, из чего состоит приложение WPF, в каком порядке оно запускается и закрывается и почему долгую работу нельзя выполнять там же, где обрабатываются нажатия. Результат — первое окно приложения **OrderDesk** для оператора интернет-магазина.

## Подготовка

Нужны Windows и .NET 10 SDK. Проект создаётся один раз:

```bash
dotnet new wpf -n OrderDesk
cd OrderDesk
```

В `OrderDesk.csproj` замените `WinExe` на `Exe`, чтобы вместе с окном открывалась консоль и был виден вывод `Console.WriteLine`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <UseWPF>true</UseWPF>
  </PropertyGroup>

</Project>
```

Суффикс `-windows` и свойство `UseWPF` подключают библиотеки WPF. Примеры ниже заменяют содержимое отдельных файлов; остальные файлы остаются такими, какими их создал шаблон.

## Из чего состоит приложение

Приложение WPF похоже на офис с одним сотрудником на приёме. `Application` — сам офис: он открывается, работает и закрывается. `Window` — стойка, к которой подходят посетители. Сотрудник — **поток интерфейса** (UI thread): он по одной разбирает заявки из очереди — нажатия клавиш, щелчки, перерисовку. Эта очередь называется **диспетчером** (`Dispatcher`).

```mermaid
flowchart LR
    Main["Main()"] --> App["Application.Run()"]
    App --> Q["Dispatcher: очередь заданий"]
    Q --> H["ваши обработчики"]
    Q --> R["компоновка и отрисовка"]
    Input["мышь, клавиатура, таймеры"] --> Q
```

Каждое окно описано двумя файлами:

| Файл | Что в нём |
|---|---|
| `MainWindow.xaml` | внешний вид на [XAML](../02-xaml/basics.ru.md) — языке разметки, где элемент соответствует объекту .NET |
| `MainWindow.xaml.cs` | **code-behind**: конструктор и обработчики событий на C# |

Оба файла — части одного `partial`-класса. Вызов `InitializeComponent()` в конструкторе создаёт всё, что описано в разметке. Метод `Main` в проекте не виден: его генерирует сборка из `App.xaml`, а он создаёт объект `App` и вызывает `Run()`.

## Жизненный цикл приложения и окна

Порядок событий нужен постоянно: где загружать данные, где спрашивать про несохранённые изменения. Его проще увидеть, чем запомнить.

`App.xaml` — без `StartupUri`, окно создаётся кодом:

```xml
<Application x:Class="OrderDesk.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
</Application>
```

`App.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        Console.WriteLine("App: Startup");

        var window = new MainWindow();
        Console.WriteLine("App: window created, calling Show");
        window.Show();
        Console.WriteLine("App: Show returned");
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Console.WriteLine($"App: Exit, code {e.ApplicationExitCode}");
        base.OnExit(e);
    }
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="400" Height="250">
    <TextBlock Text="No orders yet" Margin="16" />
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
        Console.WriteLine("Window: constructor finished");

        SourceInitialized += (_, _) => Console.WriteLine("Window: SourceInitialized");
        Activated += (_, _) => Console.WriteLine("Window: Activated");
        Loaded += (_, _) => Console.WriteLine("Window: Loaded");
        ContentRendered += (_, _) => Console.WriteLine("Window: ContentRendered");
        Closing += (_, _) => Console.WriteLine("Window: Closing");
        Closed += (_, _) => Console.WriteLine("Window: Closed");
    }
}
```

`dotnet run`, затем закрыть окно крестиком:

```text
App: Startup
Window: constructor finished
App: window created, calling Show
Window: SourceInitialized
Window: Activated
Window: Loaded
App: Show returned
Window: ContentRendered
Window: Closing
Window: Closed
App: Exit, code 0
```

Что здесь произошло:

- `SourceInitialized` — у окна появился дескриптор Windows (HWND);
- `Loaded` — элементы построены и измерены; здесь обычно загружают данные. Оно сработало ещё внутри `Show()`, раньше строки `Show returned`;
- `ContentRendered` — содержимое впервые нарисовано, уже после возврата из `Show()`;
- `Closing` — окно собирается закрыться, и это ещё можно отменить (`e.Cancel = true`);
- `Closed`, затем `Exit` — окно закрыто, приложение завершается.

## Реакция на действия пользователя

Элементу в разметке дают имя (`x:Name`), чтобы обращаться к нему из кода, и подписывают обработчик атрибутом события.

`MainWindow.xaml` (файл `App.xaml` снова с `StartupUri="MainWindow.xaml"`, `App.xaml.cs` — пустой класс из шаблона):

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="400" Height="300">
    <StackPanel Margin="16">
        <TextBlock Text="Customer" />
        <TextBox x:Name="CustomerBox" Text="Anna" />
        <Button Content="Add order" Margin="0,8" Click="OnAddOrderClick" />
        <ListBox x:Name="OrdersList" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private int _lastNumber = 1000;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnAddOrderClick(object sender, RoutedEventArgs e)
    {
        string customer = CustomerBox.Text.Trim();
        if (customer.Length == 0)
        {
            Console.WriteLine("Rejected: customer name is empty");
            return;
        }

        string order = $"ORD-{++_lastNumber}: {customer}";
        OrdersList.Items.Add(order);
        CustomerBox.Clear();
        Console.WriteLine($"Added {order}; orders in list: {OrdersList.Items.Count}");
    }
}
```

Два нажатия «Add order» подряд:

```text
Added ORD-1001: Anna; orders in list: 1
Rejected: customer name is empty
```

Первое нажатие добавило строку и очистило поле, поэтому второе отклонено. `StackPanel` ставит элементы друг под другом — о панелях в модуле [03 · Компоновка](../03-layout/basics.ru.md). Чтение и запись свойств по именам элементов годится для маленьких окон; в больших приложениях данные и разметку связывают привязкой ([модуль 05](../05-data-binding/basics.ru.md)).

## Несколько окон и завершение

Дополнительное окно показывают методом `Show` (не блокирует остальные) или `ShowDialog` (модальное: пока оно открыто, главное недоступно). Свойство `Owner` делает окно подчинённым: оно остаётся поверх владельца и закрывается вместе с ним.

Когда приложение завершается, решает **`ShutdownMode`**:

| Значение | Приложение завершается |
|---|---|
| `OnLastWindowClose` (по умолчанию) | когда закрыто последнее окно |
| `OnMainWindowClose` | когда закрыто главное окно (`MainWindow`) |
| `OnExplicitShutdown` | только по вызову `Shutdown()` |

`App.xaml`:

```xml
<Application x:Class="OrderDesk.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             ShutdownMode="OnMainWindowClose"
             StartupUri="MainWindow.xaml">
</Application>
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="400" Height="200">
    <Button Content="Show details" Margin="16" Click="OnShowDetailsClick" />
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
    }

    private void OnShowDetailsClick(object sender, RoutedEventArgs e)
    {
        var details = new Window { Title = "Order details", Width = 300, Height = 150, Owner = this };
        details.Closed += (_, _) => Console.WriteLine("Details closed");
        details.Show();

        Console.WriteLine($"Open windows: {Application.Current.Windows.Count}");
        Console.WriteLine($"Main window: {Application.Current.MainWindow.Title}");
        Console.WriteLine($"Owned by main: {OwnedWindows.Count}");
    }
}
```

Нажать «Show details», затем закрыть главное окно:

```text
Open windows: 2
Main window: Order desk
Owned by main: 1
Details closed
```

## Поток интерфейса

Свойства элементов можно менять только из потока, который их создал. Долгая операция в обработчике занимает этот поток, и окно перестаёт отвечать. Поэтому работу уносят с него через [`async`/`await`](../../../csharp/modules/10-async-await/basics.ru.md), а к элементам из фонового потока обращаются через `Dispatcher`.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="400" Height="200">
    <TextBlock x:Name="StatusText" Text="Loading orders..." Margin="16" />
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
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        Console.WriteLine($"UI thread: {Environment.CurrentManagedThreadId}, {Thread.CurrentThread.GetApartmentState()}");

        await Task.Run(() =>
        {
            Console.WriteLine($"Pool thread: {Environment.CurrentManagedThreadId}");
            Console.WriteLine($"CheckAccess: {StatusText.CheckAccess()}");
            try
            {
                StatusText.Text = "3 orders";
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"{ex.GetType().Name} on direct update");
            }

            Dispatcher.Invoke(() => StatusText.Text = "3 orders");
        });

        Console.WriteLine($"After await: thread {Environment.CurrentManagedThreadId}, text = {StatusText.Text}");
    }
}
```

Вывод (номера потоков у вас могут быть другими):

```text
UI thread: 2, STA
Pool thread: 4
CheckAccess: False
InvalidOperationException on direct update
After await: thread 2, text = 3 orders
```

`Task.Run` выполнил лямбду в потоке пула. Прямое присваивание там вызвало исключение, а `Dispatcher.Invoke` передал его в поток интерфейса и дождался выполнения. После `await` метод продолжился снова в потоке 2: WPF возвращает продолжение в поток интерфейса, и менять элементы там можно напрямую.

## Когда использовать

**Подходит:** настольные инструменты и бизнес-приложения только под Windows; сложные формы, таблицы и панели; доступ к устройствам и API Windows.

**Не подходит:** нужны macOS, Linux или мобильные устройства; приложение должно открываться в браузере.

| Технология | Платформы | Интерфейс | Когда выбирать |
|---|---|---|---|
| WPF | Windows | XAML, свои стили и шаблоны | развитые настольные приложения под Windows |
| WinForms | Windows | дизайнер и код | простые утилиты, поддержка старого кода |
| WinUI 3 | Windows | XAML, элементы Windows App SDK | новый интерфейс в стиле Windows 11 |
| .NET MAUI | Windows, macOS, iOS, Android | XAML | один код для настольных и мобильных |
| Avalonia | Windows, macOS, Linux и другие | XAML, похожий на WPF | кроссплатформенный настольный интерфейс |
| [Blazor](../../../blazor/overview.ru.md) | браузер | Razor, HTML и CSS | веб-приложение на C# |

## Попробуйте сами

<details>
<summary>Убрать в примере с двумя окнами Owner = this и ShutdownMode. Что будет при закрытии главного окна?</summary>

Окно деталей останется, и приложение продолжит работать: по умолчанию действует `OnLastWindowClose`, а неподчинённое окно не закрывается вместе с главным.

</details>

<details>
<summary>Заменить в примере с потоками Task.Run на прямой вызов Thread.Sleep(5000) в OnLoaded. Что увидит пользователь?</summary>

Окно появится пустым и пять секунд не будет отвечать: поток интерфейса занят и не обрабатывает ни отрисовку, ни ввод.

</details>

## Ошибки новичка

- ❌ Долгая работа прямо в обработчике → ✅ `await` асинхронной операции или `Task.Run` для вычислений.
- ❌ Изменение элементов из фонового потока → ✅ вернуться в поток интерфейса через `await` или `Dispatcher`.
- ❌ Загрузка данных в конструкторе окна → ✅ в обработчике `Loaded`: окно уже есть, ошибку можно показать пользователю.

## Итоги

- Приложение — это `Application`, окна и цикл обработки очереди `Dispatcher` в одном потоке интерфейса.
- Окно состоит из XAML и code-behind одного класса.
- Порядок: `Startup` → конструктор → `Loaded` → `ContentRendered` → `Closing` → `Closed` → `Exit`.
- `ShutdownMode` определяет момент завершения; по умолчанию — после последнего окна.
- Элементы меняют только из потока интерфейса.

**Дальше:** что именно означают элементы и атрибуты в `.xaml` и как из них получаются объекты — [02 · XAML](../02-xaml/basics.ru.md).

## Связанные материалы

- [Windows Forms: первое приложение](../../../winforms/modules/01-first-app/basics.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/basics.ru.md)
- [02 · XAML](../02-xaml/basics.ru.md)

## Источники

- [Application management overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/app-development/application-management-overview)
- [Threading model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model)
- [Windows overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/windows/)
