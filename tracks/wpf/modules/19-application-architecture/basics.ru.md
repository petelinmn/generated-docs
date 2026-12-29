---
title: "Архитектура приложения: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 19-application-architecture
part: 3
tags: [wpf, mvvm, dependency-injection, generic-host, messaging]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Архитектура приложения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · MVVM и команды](../06-mvvm-and-commands/basics.ru.md), [13 · Потоки и async](../13-threading-and-async/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В **OrderDesk** десять окон, и каждое само создаёт хранилище заказов, а `INotifyPropertyChanged` и команды переписываются вручную. Нужны одно место сборки объектов и меньше повторяющегося кода.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка) и два пакета:

```powershell
dotnet add package CommunityToolkit.Mvvm --version 8.4.2
dotnet add package Microsoft.Extensions.Hosting --version 11.0.1
```

## Три инструмента

- **Внедрение зависимостей** (dependency injection, DI): класс получает нужное через конструктор, а создаёт объекты контейнер.
- **Generic Host** — стандартная «обвязка» .NET: контейнер, конфигурация, логи.
- **CommunityToolkit.Mvvm** — библиотека, генерирующая код свойств и команд по атрибутам.

```mermaid
flowchart LR
    H["Host (container)"] --> W["MainWindow"] --> M["MainViewModel"] --> R["IOrderRepository"]
    H --> S["StatusViewModel"]
    M -- "OrdersLoaded" --> S
```

`StartupUri` из `App.xaml` убирают: окно должен создать контейнер.

`App.xaml`:

```xml
<Application x:Class="OrderDesk.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             Startup="OnStartup"
             Exit="OnExit">
</Application>
```

`App.xaml.cs`:

```csharp
using System.Windows;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace OrderDesk;

public partial class App : Application
{
    private IHost? _host;

    private async void OnStartup(object sender, StartupEventArgs e)
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders().AddSimpleConsole(o => o.SingleLine = true);
        builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
        builder.Services.AddSingleton<IOrderRepository, InMemoryOrders>();
        builder.Services.AddSingleton<IMessenger, WeakReferenceMessenger>();
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<StatusViewModel>();
        builder.Services.AddSingleton<MainWindow>();

        _host = builder.Build();
        await _host.StartAsync();
        _host.Services.GetRequiredService<MainWindow>().Show();
    }

    private async void OnExit(object sender, ExitEventArgs e)
    {
        if (_host is null) return;
        await _host.StopAsync();
        _host.Dispose();
    }
}
```

`Orders.cs`:

```csharp
namespace OrderDesk;

public record Order(string Customer, decimal Total);

public interface IOrderRepository
{
    Task<IReadOnlyList<Order>> LoadAsync();
}

public class InMemoryOrders : IOrderRepository
{
    public async Task<IReadOnlyList<Order>> LoadAsync()
    {
        await Task.Delay(50);
        return [new("Anna", 120m), new("Boris", 900m)];
    }
}
```

`ViewModels.cs`:

```csharp
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;

namespace OrderDesk;

public sealed record OrdersLoaded(int Count);

public partial class MainViewModel(IOrderRepository repository, IMessenger messenger,
    ILogger<MainViewModel> logger) : ObservableObject
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadCommand))]
    public partial bool IsLoaded { get; set; }

    public ObservableCollection<Order> Orders { get; } = [];

    [RelayCommand(CanExecute = nameof(CanLoad))]
    private async Task LoadAsync()
    {
        foreach (var order in await repository.LoadAsync())
            Orders.Add(order);
        IsLoaded = true;
        logger.LogInformation("Loaded {Count} orders", Orders.Count);
        messenger.Send(new OrdersLoaded(Orders.Count));
    }

    private bool CanLoad() => !IsLoaded;
}

public partial class StatusViewModel : ObservableRecipient, IRecipient<OrdersLoaded>
{
    public StatusViewModel(IMessenger messenger) : base(messenger) => IsActive = true;

    [ObservableProperty]
    public partial string Text { get; set; } = "Not loaded";

    public void Receive(OrdersLoaded message) => Text = $"Orders: {message.Count}";
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="420" Height="320">
    <DockPanel Margin="8">
        <Button x:Name="Load" DockPanel.Dock="Top" Content="Load" Command="{Binding Main.LoadCommand}" />
        <TextBlock x:Name="Status" DockPanel.Dock="Bottom" Text="{Binding Status.Text}" />
        <ListBox x:Name="List" ItemsSource="{Binding Main.Orders}" DisplayMemberPath="Customer" />
    </DockPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel main, StatusViewModel status)
    {
        InitializeComponent();
        DataContext = new { Main = main, Status = status };
        ContentRendered += async (_, _) =>
        {
            Console.WriteLine($"before: {Status.Text}, can load={Load.IsEnabled}");
            await main.LoadCommand.ExecuteAsync(null);
            await Task.Delay(100);
            Console.WriteLine($"after:  {Status.Text}, rows={List.Items.Count}, can load={Load.IsEnabled}");
        };
    }
}
```

```text
before: Not loaded, can load=True
info: OrderDesk.MainViewModel[0] Loaded 2 orders
after:  Orders: 2, rows=2, can load=False
```

- `[ObservableProperty]` на `partial`-свойстве генерирует реализацию с уведомлением.
- `[RelayCommand]` над `LoadAsync` даёт свойство `LoadCommand` (суффикс `Async` отбрасывается) с поддержкой ожидания.
- `[NotifyCanExecuteChangedFor]` перепроверяет доступность кнопки при смене `IsLoaded`.
- `StatusViewModel` узнала о загрузке через сообщение, не ссылаясь на `MainViewModel`.
- Зависимости пришли через конструкторы; замена `InMemoryOrders` на базу — одна строка регистрации.

## Когда использовать

| Размер приложения | Что взять |
|---|---|
| одно-два окна | ручной `ViewModelBase`, объекты в `OnStartup` |
| десятки экранов | Toolkit и DI |
| модульное приложение с плагинами | фреймворк вроде Prism |

> ⚠️ Проверить: Prism упомянут по общим сведениям; его текущая лицензия и возможности не проверялись.

## Попробуйте сами

<details><summary>Убрать регистрацию <code>IOrderRepository</code>. Когда упадёт приложение?</summary>

При `GetRequiredService<MainWindow>()`: контейнер не сможет создать `MainViewModel`.

</details>

<details><summary>Зарегистрировать <code>StatusViewModel</code> как transient (новый экземпляр на каждый запрос; singleton — один на всё приложение) и взять второй экземпляр после загрузки. Что в нём?</summary>

`Not loaded`: сообщение уже прошло, мессенджер его не хранит.

</details>

## Ошибки новичка

- ❌ `IServiceProvider` в каждом классе (service locator) → ✅ зависимости в конструкторе.
- ❌ Оставить `StartupUri` вместе с `Show()` → ✅ убрать, иначе окон будет два или конструктор не найдётся.
- ❌ Сообщения вместо обычного вызова → ✅ только для несвязанных частей.

## Итоги

- Объекты собираются в одном месте — в корне композиции.
- Toolkit убирает повторяющийся код MVVM.
- Мессенджер связывает view model без ссылок.

**Дальше:** приложение готово, осталось доставить его пользователям — [20 · Развёртывание и интероп](../20-deployment-and-interop/basics.ru.md).

## Связанные материалы

- [Software design](../../../software-design/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md) — тот же контейнер и хост

## Источники

- [MVVM Toolkit](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/)
- [.NET Generic Host](https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host)
