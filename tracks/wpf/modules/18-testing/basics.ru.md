---
title: "Тестирование: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 18-testing
part: 3
tags: [wpf, unit-testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · MVVM и команды](../06-mvvm-and-commands/basics.ru.md), [13 · Потоки и async](../13-threading-and-async/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Расчёт суммы в **OrderDesk** сломался после переименования свойства, и это заметил оператор, а не разработчик. Нужны тесты: быстрые на логику view model и несколько на сам вид.

## Подготовка

Два проекта в одном решении: приложение и тесты.

```powershell
dotnet new sln -n Code
dotnet new wpf -n OrderDesk
dotnet new classlib -n OrderDesk.Tests
dotnet sln add OrderDesk OrderDesk.Tests
```

`OrderDesk.Tests/OrderDesk.Tests.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <UseWPF>true</UseWPF>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="xunit.v3" Version="4.0.4" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\OrderDesk\OrderDesk.csproj" />
  </ItemGroup>

</Project>
```

`global.json` в корне решения включает раннер, которым пользуется xUnit v3:

```json
{
  "test": {
    "runner": "Microsoft.Testing.Platform"
  }
}
```

Запуск: `dotnet test` в папке решения.

## Что и чем проверять

```mermaid
flowchart TD
    V["view model tests<br>many, milliseconds, no window"] --> E["element tests<br>fewer, STA thread"] --> U["UI tests<br>few, real application"]
```

[MVVM](../06-mvvm-and-commands/basics.ru.md) нужен в том числе ради этого: view model не знает о WPF-элементах и проверяется обычным тестом.

`OrderDesk/OrderViewModel.cs`:

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OrderDesk;

public class OrderViewModel : INotifyPropertyChanged
{
    private int _quantity = 1;

    public decimal Price { get; init; } = 100m;

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (_quantity == value) return;
            _quantity = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Total));
        }
    }

    public decimal Total => Price * Quantity;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
```

`OrderDesk.Tests/ViewModelTests.cs`:

```csharp
using Xunit;

namespace OrderDesk.Tests;

public class ViewModelTests
{
    [Fact]
    public void Changing_quantity_notifies_total()
    {
        var model = new OrderViewModel();
        var changed = new List<string?>();
        model.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        model.Quantity = 3;

        Assert.Equal(300m, model.Total);
        Assert.Equal(["Quantity", "Total"], changed);
    }
}
```

## Тесты элементов

Элементы WPF можно создавать только в потоке **STA** (single-threaded apartment), а поток теста таким не является. Помощник запускает тело теста в новом STA-потоке и переносит исключение обратно.

`OrderDesk/OrderView.xaml`:

```xml
<UserControl x:Class="OrderDesk.OrderView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <StackPanel>
        <TextBox x:Name="QuantityBox" Text="{Binding Quantity, UpdateSourceTrigger=PropertyChanged}" />
        <TextBlock x:Name="TotalText" Text="{Binding Total, StringFormat=N2}" />
    </StackPanel>
</UserControl>
```

`OrderDesk/OrderView.xaml.cs`:

```csharp
using System.Windows.Controls;

namespace OrderDesk;

public partial class OrderView : UserControl
{
    public OrderView() => InitializeComponent();
}
```

`OrderDesk/MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <local:OrderView />
</Window>
```

`OrderDesk/MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new OrderViewModel();
    }
}
```

`OrderDesk.Tests/Sta.cs`:

```csharp
using System.Runtime.ExceptionServices;
using System.Windows.Threading;

namespace OrderDesk.Tests;

public static class Sta
{
    // WPF elements require a single-threaded apartment; test threads are MTA
    public static void Run(Action test)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { test(); }
            catch (Exception e) { failure = e; }
            finally { Dispatcher.CurrentDispatcher.InvokeShutdown(); }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null) ExceptionDispatchInfo.Throw(failure);
    }

    // Lets queued bindings and layout run
    public static void DoEvents() =>
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
}
```

`OrderDesk.Tests/ViewTests.cs`:

```csharp
using System.Diagnostics;
using System.Windows.Controls;
using Xunit;

namespace OrderDesk.Tests;

public class ViewTests
{
    [Fact]
    public void Typed_quantity_updates_total() => Sta.Run(() =>
    {
        var view = new OrderView { DataContext = new OrderViewModel() };
        Sta.DoEvents();

        // x:Name fields are internal, so tests look elements up by name
        ((TextBox)view.FindName("QuantityBox")).Text = "3";
        Sta.DoEvents();

        Assert.Equal(300m.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("en-US")),
            ((TextBlock)view.FindName("TotalText")).Text);
    });

    [Fact]
    public void View_has_no_binding_errors() => Sta.Run(() =>
    {
        var listener = new ErrorListener();
        PresentationTraceSources.Refresh();
        PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Error;
        PresentationTraceSources.DataBindingSource.Listeners.Add(listener);
        try
        {
            _ = new OrderView { DataContext = new OrderViewModel() };
            Sta.DoEvents();
            Assert.Empty(listener.Messages);
        }
        finally
        {
            PresentationTraceSources.DataBindingSource.Listeners.Remove(listener);
        }
    });

    private sealed class ErrorListener : TraceListener
    {
        public List<string> Messages { get; } = [];
        public override void Write(string? message) { }
        public override void WriteLine(string? message) => Messages.Add(message ?? "");
    }
}
```

Окно не нужно: элемент создаётся сам по себе, а `DoEvents` даёт отработать привязкам из очереди диспетчера. Все три теста проходят. Если в разметке написать `Totl` вместо `Total`, падают оба теста вида:

```text
Assert.Equal() Failure: Strings differ
Assert.Empty() Failure: Collection was not empty
Collection: ["BindingExpression path error: 'Totl' property not "···]
```

## Когда использовать

| Что проверить | Тест |
|---|---|
| расчёты, команды, проверки | view model |
| привязки, шаблоны, свой элемент | элемент в STA |
| сквозной сценарий | UI Automation (интерфейс Windows, через который одна программа управляет элементами другой) |

## Попробуйте сами

<details><summary>Убрать <code>Sta.Run</code> из теста вида. Что произойдёт?</summary>

Создание `OrderView` бросит `InvalidOperationException`: вызывающий поток должен быть STA.

</details>

<details><summary>Убрать второй <code>DoEvents</code> в первом тесте вида. Пройдёт ли он?</summary>

Обычные привязки обновляются сразу, так что пройдёт; но расчёт на это хрупок: отложенные действия без `DoEvents` не выполнятся.

</details>

## Ошибки новичка

- ❌ Логика в code-behind → ✅ во view model.
- ❌ Тест вида в обычном потоке → ✅ STA.
- ❌ `Thread.Sleep` в ожидании привязки → ✅ отработать очередь диспетчера.

## Итоги

- Основная масса тестов — на view model.
- Элементы тестируются в STA без окна.
- Ошибки привязки можно превратить в падающий тест.

**Дальше:** как собрать приложение из многих view model и сервисов — [19 · Архитектура приложения](../19-application-architecture/basics.ru.md).

## Связанные материалы

- [Windows Forms: тестирование](../../../winforms/modules/15-testing/basics.ru.md)
- [C#](../../../csharp/overview.ru.md)

## Источники

- [xUnit.net v3: getting started](https://xunit.net/docs/getting-started/v3/getting-started)
- [PresentationTraceSources](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.presentationtracesources)
