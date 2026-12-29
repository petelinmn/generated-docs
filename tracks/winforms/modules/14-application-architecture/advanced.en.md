---
title: "Application architecture: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 14-application-architecture
part: 3
tags: [winforms, mvp, mvvm, dependency-injection, generic-host]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Application architecture: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## MVVM

A view model knows nothing about the form: the form binds properties ([module 06](../06-data-binding/basics.en.md)) and commands ([module 09](../09-menus-and-toolbars/advanced.en.md)) to it.

`MainForm.cs`:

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

```text
enabled=False
enabled=True, model=Anna
Saved: Anna
```

- The button disabled and enabled itself from `CanExecute`.
- Not one condition is left in the form, only bindings.
- In a real project the command and notification base classes come from a library such as CommunityToolkit.Mvvm.

## DI and the Generic Host

**Dependency injection** (DI): an object receives the services it needs in its constructor, and a container creates everything. It needs the `Microsoft.Extensions.Hosting` package (`dotnet add package Microsoft.Extensions.Hosting`).

`Program.cs`:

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

`MainForm.cs`:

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

```text
orders: 2
new form each time: True, sees 2 orders
```

- The `MainForm` constructor names its dependencies; there is no `new` for them in the form.
- Dialogs must be new every time, so a `Func<OrderForm>` factory is injected, and whoever receives the form disposes it.
- A transient `IDisposable` resolved from the root container is retained by the container until it is disposed. For often opened dialogs create a scope (`CreateScope`) or build the form in a factory with `ActivatorUtilities.CreateInstance`.

## Best practices

- Dependencies through the constructor, no service locator in forms.
- The View interface speaks the domain language.
- A presenter's async operations return `Task`.
- Split long forms into `UserControl`s with their own presenters.

## Common mistakes

- ❌ An `IServiceProvider` passed into every form.
- ❌ A presenter calling `MessageBox.Show` directly.
- ❌ A designer that no longer opens a form whose constructor requires parameters — keep a parameterless one for the designer if you need it.

## Comparison with other tracks

In WPF MVVM is the main approach thanks to rich binding. In WinForms MVP is more common; MVVM became handier with `Command` and `DataContext`.

## Related materials

- [15 · Testing](../15-testing/basics.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)

## Sources

- [.NET Generic Host](https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host)
- [Dependency injection guidelines](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines)
