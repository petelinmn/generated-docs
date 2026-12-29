---
title: "Exercises: Application architecture"
lang: en
track: winforms
kind: module
doc: exercises
slug: 14-application-architecture
part: 3
tags: [winforms, mvp, mvvm, dependency-injection, generic-host]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: Application architecture

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 MVP

**Task:** an order form with a presenter and a store behind an interface.

**Expected result:**

```text
Enter a name
Saved, orders: 1
```

<details><summary>Hint</summary>

`IOrderView`, `OrderPresenter`.

</details>

<details><summary>Solution</summary>

```csharp
namespace OrderDesk;

public interface IOrderView
{
    string Customer { get; }
    event EventHandler? SaveRequested;
    void ShowError(string message);
    void ShowSaved(int count);
}

public interface IOrderStore
{
    int Count { get; }
    void Add(string customer);
}

public sealed class MemoryOrderStore : IOrderStore
{
    private readonly List<string> _orders = [];
    public int Count => _orders.Count;
    public void Add(string customer) => _orders.Add(customer);
}

public sealed class OrderPresenter
{
    public OrderPresenter(IOrderView view, IOrderStore store)
    {
        view.SaveRequested += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(view.Customer))
            {
                view.ShowError("Enter a name");
                return;
            }
            store.Add(view.Customer.Trim());
            view.ShowSaved(store.Count);
        };
    }
}

public class MainForm : Form, IOrderView
{
    private readonly TextBox _customer = new() { Location = new Point(12, 12), Width = 200 };
    private readonly Button _save = new() { Location = new Point(12, 44), Text = "Save" };
    private readonly Label _status = new() { Location = new Point(100, 49), AutoSize = true };

    public MainForm()
    {
        Text = "Order desk";
        Controls.AddRange(_customer, _save, _status);
        _save.Click += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);
        _ = new OrderPresenter(this, new MemoryOrderStore());

        Shown += (_, _) =>
        {
            _save.PerformClick();
            Console.WriteLine(_status.Text);
            _customer.Text = "Anna";
            _save.PerformClick();
            Console.WriteLine(_status.Text);
        };
    }

    public string Customer => _customer.Text;
    public event EventHandler? SaveRequested;
    public void ShowError(string message) => _status.Text = message;
    public void ShowSaved(int count) => _status.Text = $"Saved, orders: {count}";
}
```

</details>

## 2. 🟡 MVVM

**Task:** the same with a view model and a command.

**Expected result:**

```text
enabled=False
enabled=True, model=Anna
Saved: Anna
```

<details><summary>Hint</summary>

`INotifyPropertyChanged`, `Button.Command`.

</details>

<details><summary>Solution</summary>

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace OrderDesk;

public sealed class Command(Action execute, Func<bool> canExecute) : ICommand
{
    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? parameter) => canExecute();
    public void Execute(object? parameter) => execute();
    public void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

public sealed class OrderViewModel : INotifyPropertyChanged
{
    private string _customer = "";
    private string _status = "";

    public OrderViewModel() =>
        Save = new Command(() => Status = $"Saved: {Customer}", () => Customer.Trim().Length > 0);

    public Command Save { get; }

    public string Customer
    {
        get => _customer;
        set { _customer = value; Changed(); Save.Refresh(); }
    }

    public string Status
    {
        get => _status;
        private set { _status = value; Changed(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Changed([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new(name));
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var model = new OrderViewModel();
        var customer = new TextBox { Location = new Point(12, 12), Width = 200 };
        var save = new Button { Location = new Point(12, 44), Text = "Save" };
        var status = new Label { Location = new Point(100, 49), AutoSize = true };
        Controls.AddRange(customer, save, status);

        customer.DataBindings.Add(nameof(customer.Text), model, nameof(model.Customer), false, DataSourceUpdateMode.OnPropertyChanged);
        status.DataBindings.Add(nameof(status.Text), model, nameof(model.Status));
        save.Command = model.Save;

        Shown += (_, _) =>
        {
            Console.WriteLine($"enabled={save.Enabled}");
            customer.Text = "Anna";
            Console.WriteLine($"enabled={save.Enabled}, model={model.Customer}");
            save.PerformClick();
            Console.WriteLine(status.Text);
        };
    }
}
```

</details>

## 3. 🔴 Wiring with DI

**Task:** create the main form and dialogs with a container.

**Expected result:**

```text
orders: 2
new form each time: True, sees 2 orders
```

<details><summary>Hint</summary>

`Host.CreateApplicationBuilder`, `Func<OrderForm>`.

</details>

<details><summary>Solution</summary>

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace OrderDesk;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var builder = Host.CreateApplicationBuilder();
        builder.Services.AddSingleton<IOrderStore, MemoryOrderStore>();
        builder.Services.AddTransient<OrderForm>();
        builder.Services.AddSingleton<Func<OrderForm>>(services => services.GetRequiredService<OrderForm>);
        builder.Services.AddSingleton<MainForm>();

        using var host = builder.Build();
        Application.Run(host.Services.GetRequiredService<MainForm>());
    }
}
```

```csharp
namespace OrderDesk;

public interface IOrderStore
{
    IReadOnlyList<string> All();
}

public sealed class MemoryOrderStore : IOrderStore
{
    public IReadOnlyList<string> All() => ["Anna", "Boris"];
}

public sealed class OrderForm(IOrderStore store) : Form
{
    public int Load() => store.All().Count;
}

public class MainForm : Form
{
    public MainForm(IOrderStore store, Func<OrderForm> createOrderForm)
    {
        Text = "Order desk";
        Shown += (_, _) =>
        {
            Console.WriteLine($"orders: {store.All().Count}");
            using var first = createOrderForm();
            using var second = createOrderForm();
            Console.WriteLine($"new form each time: {first != second}, sees {first.Load()} orders");
        };
    }
}
```

</details>
