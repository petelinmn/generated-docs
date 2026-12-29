---
title: "Упражнения: Тестирование"
lang: ru
track: winforms
kind: module
doc: exercises
slug: 15-testing
part: 3
tags: [winforms, testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Тестирование

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Тесты презентера

**Задача:** проверьте отказ для пустого имени и обрезку пробелов.

**Ожидаемый результат** (вместе с тестами элементов):

```text
OrderDesk.Tests  Total: 5, Errors: 0, Failed: 0, Skipped: 0, Not Run: 0
```

<details><summary>Подсказка</summary>

`FakeView`, `[Theory]`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Runtime.ExceptionServices;
using Xunit;

namespace OrderDesk.Tests;

public static class Sta
{
    // Controls require an STA thread; xUnit runs tests on pool (MTA) threads.
    public static void Run(Action test)
    {
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            try { test(); }
            catch (Exception e) { failure = ExceptionDispatchInfo.Capture(e); }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        failure?.Throw();
    }
}

public interface IOrderView
{
    string Customer { get; }
    event EventHandler? SaveRequested;
    void ShowError(string message);
}

public sealed class OrderPresenter
{
    public List<string> Saved { get; } = [];

    public OrderPresenter(IOrderView view) => view.SaveRequested += (_, _) =>
    {
        if (string.IsNullOrWhiteSpace(view.Customer)) view.ShowError("Enter a name");
        else Saved.Add(view.Customer.Trim());
    };
}

public sealed class FakeView : IOrderView
{
    public string Customer { get; set; } = "";
    public string Error { get; private set; } = "";
    public event EventHandler? SaveRequested;
    public void ShowError(string message) => Error = message;
    public void Save() => SaveRequested?.Invoke(this, EventArgs.Empty);
}

public class PresenterTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_name_is_rejected(string name)
    {
        var view = new FakeView { Customer = name };
        var presenter = new OrderPresenter(view);

        view.Save();

        Assert.Equal("Enter a name", view.Error);
        Assert.Empty(presenter.Saved);
    }

    [Fact]
    public void Name_is_trimmed()
    {
        var view = new FakeView { Customer = " Anna " };
        var presenter = new OrderPresenter(view);

        view.Save();

        Assert.Equal(["Anna"], presenter.Saved);
    }
}

public class ControlTests
{
    [Fact]
    public void Click_reaches_the_handler_on_a_shown_form() => Sta.Run(() =>
    {
        using var form = new Form { ShowInTaskbar = false };
        var button = new Button();
        var clicks = 0;
        button.Click += (_, _) => clicks++;
        form.Controls.Add(button);

        button.PerformClick();
        Assert.Equal(0, clicks); // not visible yet: the click is ignored

        form.Show();
        button.PerformClick();
        Assert.Equal(1, clicks);
    });

    [Fact]
    public void Binding_needs_a_binding_context() => Sta.Run(() =>
    {
        var model = new { Name = "Anna" };
        using var form = new Form { ShowInTaskbar = false };
        var box = new TextBox();
        box.DataBindings.Add("Text", model, "Name");
        form.Controls.Add(box);
        Assert.Equal("", box.Text);

        form.Show();
        Assert.Equal("Anna", box.Text);
    });
}
```

</details>

## 2. 🟡 Кнопка во время загрузки

**Задача:** убедитесь, что кнопка отключена, пока загрузка идёт.

**Ожидаемый результат:**

```text
OrderDesk.Tests  Total: 2, Errors: 0, Failed: 0, Skipped: 0, Not Run: 0
```

<details><summary>Подсказка</summary>

`TaskCompletionSource`, `Application.Run`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Runtime.ExceptionServices;
using Xunit;

namespace OrderDesk.Tests;

public static class Sta
{
    // Runs an async test on an STA thread with a real message loop, so await comes back to it.
    public static void RunAsync(Func<Task> test)
    {
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
            var context = new ApplicationContext();
            SynchronizationContext.Current!.Post(async _ =>
            {
                try { await test(); }
                catch (Exception e) { failure = ExceptionDispatchInfo.Capture(e); }
                finally { context.ExitThread(); }
            }, null);
            Application.Run(context);
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "the UI test hung");
        failure?.Throw();
    }
}

public sealed class ImportForm : Form
{
    public readonly Button Import = new() { Name = "import", Text = "&Import" };
    public readonly Label Status = new();
    public Task Loading { get; private set; } = Task.CompletedTask;

    public ImportForm(Func<Task<int>> load)
    {
        Controls.AddRange(Import, Status);
        Import.Click += (_, _) => Loading = LoadAsync(load);
    }

    private async Task LoadAsync(Func<Task<int>> load)
    {
        Import.Enabled = false;
        try { Status.Text = $"orders: {await load()}"; }
        finally { Import.Enabled = true; }
    }
}

public class ImportFormTests
{
    [Fact]
    public void Button_is_disabled_while_loading() => Sta.RunAsync(async () =>
    {
        var gate = new TaskCompletionSource<int>();
        using var form = new ImportForm(() => gate.Task) { ShowInTaskbar = false };
        form.Show();

        form.Import.PerformClick();
        Assert.False(form.Import.Enabled);

        gate.SetResult(3);
        await form.Loading;

        Assert.True(form.Import.Enabled);
        Assert.Equal("orders: 3", form.Status.Text);
    });

    [Fact]
    public void Controls_are_accessible() => Sta.RunAsync(() =>
    {
        using var form = new ImportForm(() => Task.FromResult(0)) { ShowInTaskbar = false };
        form.Show();

        Assert.Same(form.Import, form.Controls.Find("import", true).Single());
        Assert.Equal("Import", form.Import.AccessibilityObject.Name);
        return Task.CompletedTask;
    });
}
```

</details>

## 3. 🔴 Ошибка загрузки

**Задача:** добавьте тест: при исключении загрузки кнопка снова включена.

<details><summary>Подсказка</summary>

`gate.SetException`, `Assert.ThrowsAsync`.

</details>

<details><summary>Решение</summary>

Вызовите `gate.SetException(new IOException())`, затем `await Assert.ThrowsAsync<IOException>(() => form.Loading)` и `Assert.True(form.Import.Enabled)`. Задача `Loading` хранит исключение, поэтому в `ThreadException` оно не уходит.

</details>
