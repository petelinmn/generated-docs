---
title: "Архитектура приложения: продвинутая теория"
lang: ru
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

# Архитектура приложения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## MVVM

Модель представления не знает о форме совсем: форма привязывает к ней свойства ([модуль 06](../06-data-binding/basics.ru.md)) и команды ([модуль 09](../09-menus-and-toolbars/advanced.ru.md)).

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

- Кнопка сама отключилась и включилась по `CanExecute`.
- В форме не осталось ни одного условия — только привязки.
- В настоящем проекте базовые классы команды и уведомлений берут из библиотеки, например CommunityToolkit.Mvvm.

## DI и Generic Host

**Внедрение зависимостей** (DI): объект получает нужные ему службы в конструктор, а создаёт всё контейнер. Нужен пакет `Microsoft.Extensions.Hosting` (`dotnet add package Microsoft.Extensions.Hosting`).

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

- Конструктор `MainForm` называет свои зависимости; `new` для них в форме нет.
- Диалоги нужны каждый раз новые, поэтому внедряют фабрику `Func<OrderForm>`, а освобождает форму тот, кто её получил.
- Временный (transient) объект с `IDisposable`, взятый из корневого контейнера, контейнер удерживает до своего освобождения. Для часто открываемых диалогов создают область (`CreateScope`) или собирают форму фабрикой с `new` и `ActivatorUtilities.CreateInstance`.

## Лучшие практики

- Зависимости — через конструктор, без `ServiceLocator` в формах.
- Интерфейс View говорит языком предметной области.
- Асинхронные операции презентера возвращают `Task`.
- Длинные формы делить на `UserControl` со своими презентерами.

## Частые ошибки

- ❌ `IServiceProvider`, переданный в каждую форму.
- ❌ Презентер, вызывающий `MessageBox.Show` напрямую.
- ❌ Дизайнер, перестающий открывать форму из-за конструктора только с параметрами — держите и беспараметрический для дизайнера, если он нужен.

## Сравнение с другими треками

В WPF MVVM — основной подход благодаря богатой привязке. В WinForms чаще встречается MVP; MVVM стал удобнее с появлением `Command` и `DataContext`.

## Связанные материалы

- [15 · Тестирование](../15-testing/basics.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)

## Источники

- [.NET Generic Host](https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host)
- [Dependency injection guidelines](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines)
