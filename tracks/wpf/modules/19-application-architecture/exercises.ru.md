---
title: "Упражнения: Архитектура приложения"
lang: ru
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

# Упражнения: Архитектура приложения

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Окно из контейнера

**Задача:** уберите `StartupUri` и создайте главное окно через хост.

**Ожидаемый результат:**

```text
before: Not loaded, can load=True
```

<details><summary>Подсказка</summary>

`Startup`, `GetRequiredService`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Команда загрузки

**Задача:** асинхронная команда, отключающаяся после загрузки.

**Ожидаемый результат:**

```text
after:  Orders: 2, rows=2, can load=False
```

<details><summary>Подсказка</summary>

`[RelayCommand(CanExecute = …)]`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Навигация

**Задача:** напишите оболочку с двумя экранами, переключаемыми по view model.

<details><summary>Подсказка</summary>

`ContentControl`, неявные `DataTemplate`, свойство `Current`.

</details>

<details><summary>Решение</summary>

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
