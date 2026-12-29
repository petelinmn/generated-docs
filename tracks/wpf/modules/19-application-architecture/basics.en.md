---
title: "Application architecture: basics"
lang: en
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

# Application architecture: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · MVVM and commands](../06-mvvm-and-commands/basics.en.md), [13 · Threading and async](../13-threading-and-async/basics.en.md) · **Time:** ~1 h

## What this module is about

**OrderDesk** has ten windows, each creating its own order repository, and `INotifyPropertyChanged` and commands are written by hand. You need one place that assembles objects and less repeated code.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation) and two packages:

```powershell
dotnet add package CommunityToolkit.Mvvm --version 8.4.2
dotnet add package Microsoft.Extensions.Hosting --version 11.0.1
```

## Three tools

- **Dependency injection** (DI): a class receives what it needs through the constructor, and a container creates the objects.
- **Generic Host** is the standard .NET plumbing: container, configuration, logs.
- **CommunityToolkit.Mvvm** is a library that generates property and command code from attributes.

```mermaid
flowchart LR
    H["Host (container)"] --> W["MainWindow"] --> M["MainViewModel"] --> R["IOrderRepository"]
    H --> S["StatusViewModel"]
    M -- "OrdersLoaded" --> S
```

`StartupUri` is removed from `App.xaml`: the container must create the window.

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

- `[ObservableProperty]` on a `partial` property generates an implementation with notification.
- `[RelayCommand]` over `LoadAsync` gives a `LoadCommand` property (the `Async` suffix is dropped) with awaiting support.
- `[NotifyCanExecuteChangedFor]` re-queries the button when `IsLoaded` changes.
- `StatusViewModel` learned about the load from a message without referencing `MainViewModel`.
- Dependencies came through constructors; swapping `InMemoryOrders` for a database is one registration line.

## When to use

| Application size | What to use |
|---|---|
| one or two windows | a hand-written `ViewModelBase`, objects in `OnStartup` |
| dozens of screens | the Toolkit and DI |
| a modular application with plugins | a framework such as Prism |

> ⚠️ Проверить: Prism is mentioned from general knowledge; its current licensing and features were not checked.

## Try it yourself

<details><summary>Remove the <code>IOrderRepository</code> registration. When does the application fail?</summary>

At `GetRequiredService<MainWindow>()`: the container cannot create `MainViewModel`.

</details>

<details><summary>Register <code>StatusViewModel</code> as transient (a new instance per request; singleton means one for the whole application) and resolve a second instance after loading. What is in it?</summary>

`Not loaded`: the message is gone, the messenger does not keep it.

</details>

## Beginner mistakes

- ❌ `IServiceProvider` in every class (service locator) → ✅ constructor dependencies.
- ❌ Keeping `StartupUri` together with `Show()` → ✅ remove it, or there are two windows or no suitable constructor.
- ❌ Messages instead of a plain call → ✅ only between unrelated parts.

## Summary

- Objects are assembled in one place — the composition root.
- The Toolkit removes repetitive MVVM code.
- A messenger connects view models without references.

**Next:** the application is ready, now deliver it to users — [20 · Deployment and interop](../20-deployment-and-interop/basics.en.md).

## Related materials

- [Software design](../../../software-design/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md) — the same container and host

## Sources

- [MVVM Toolkit](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/)
- [.NET Generic Host](https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host)
