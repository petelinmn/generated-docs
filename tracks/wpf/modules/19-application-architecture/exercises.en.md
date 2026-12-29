---
title: "Exercises: Application architecture"
lang: en
track: wpf
kind: module
doc: exercises
slug: 19-application-architecture
part: 3
tags: [wpf, mvvm, dependency-injection, generic-host, messaging]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: Application architecture

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 A window from the container

**Task:** remove `StartupUri` and create the main window through a host.

**Expected result:**

```text
before: Not loaded, can load=True
```

<details><summary>Hint</summary>

`Startup`, `GetRequiredService`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 A load command

**Task:** an async command that disables itself after loading.

**Expected result:**

```text
after:  Orders: 2, rows=2, can load=False
```

<details><summary>Hint</summary>

`[RelayCommand(CanExecute = …)]`.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🔴 Navigation

**Task:** write a shell with two screens switched by view model.

<details><summary>Hint</summary>

`ContentControl`, implicit `DataTemplate`s, a `Current` property.

</details>

<details><summary>Solution</summary>

```csharp
public partial class ShellViewModel(IServiceProvider services) : ObservableObject
{
    [ObservableProperty]
    public partial ObservableObject? Current { get; set; }

    public void Open<T>() where T : ObservableObject => Current = services.GetRequiredService<T>();
}
```

```xml
<ContentControl Content="{Binding Current}">
    <ContentControl.Resources>
        <DataTemplate DataType="{x:Type local:MainViewModel}">
            <ListBox ItemsSource="{Binding Orders}" DisplayMemberPath="Customer" />
        </DataTemplate>
        <DataTemplate DataType="{x:Type local:StatusViewModel}">
            <TextBlock Text="{Binding Text}" />
        </DataTemplate>
    </ContentControl.Resources>
</ContentControl>
```

</details>
