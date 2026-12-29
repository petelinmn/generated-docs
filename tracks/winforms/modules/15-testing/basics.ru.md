---
title: "Тестирование: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 15-testing
part: 3
tags: [winforms, testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [14 · Архитектура приложения](../14-application-architecture/basics.ru.md), [10 · Потоки и асинхронность](../10-threading-and-async/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В **OrderDesk** правила вынесены в презентер. Теперь их нужно проверять автоматически, а заодно убедиться, что кнопки и привязки на форме настоящие. После модуля можно написать тесты для презентера и для элементов управления.

## Подготовка

Отдельный тестовый проект `OrderDesk.Tests` с пакетом `xunit.v3`. Проекты xUnit v3 — исполняемые, поэтому запускаются обычным `dotnet run`.

`OrderDesk.Tests.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <UseWindowsForms>true</UseWindowsForms>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="xunit.v3" Version="3.*" />
  </ItemGroup>

</Project>
```

В настоящем решении добавляется ссылка на проект приложения; в примере проверяемые классы лежат в самом тестовом файле.

## Два вида тестов

```mermaid
flowchart TD
    P["presenter and model tests: no windows, many, fast"]
    C["control tests: STA thread, a real form, fewer"]
    U["UI Automation: running application, few"]
    P --- C --- U
```

**STA** — режим потока, которого требуют окна Windows ([модуль 01](../01-first-app/basics.ru.md)). xUnit выполняет тесты в потоках пула, поэтому тест с элементами создаёт свой STA-поток.

`Tests.cs`:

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

Запуск `dotnet run` в папке тестов; итоговая строка:

```text
OrderDesk.Tests  Total: 5, Errors: 0, Failed: 0, Skipped: 0, Not Run: 0
```

- `FakeView` заменяет форму, и правило проверяется без окна.
- `PerformClick` по кнопке непоказанной формы ничего не делает: тест «проходил бы» впустую, если бы не проверял это.
- Привязка переносит значение, только когда у формы есть контекст привязки — здесь после `Show`.
- `ShowInTaskbar = false` не мешает работе на сборочной машине с рабочим столом.

## Когда использовать

| Тест | Ловит | Не ловит |
|---|---|---|
| презентера | ошибки правил | неверные привязки и подписки |
| элементов в STA | подписки, привязки, доступность | вид на экране |
| UI Automation | сценарий целиком | почти ничего не объясняет при падении |

## Попробуйте сами

<details><summary>Убрать <code>SetApartmentState</code> и положить на форму <code>ComboBox</code> с автодополнением. Что случится?</summary>

Исключение о том, что перед OLE-вызовами поток должен быть переведён в режим STA.

</details>

<details><summary>Убрать <code>Trim()</code> в презентере. Какой тест упадёт?</summary>

<code>Name_is_trimmed</code>.

</details>

## Ошибки новичка

- ❌ Тестировать только через окно → ✅ сначала презентер.
- ❌ `Thread.Sleep` в ожидании результата → ✅ ждать задачу.
- ❌ Оставлять формы неосвобождёнными → ✅ `using`.

## Итоги

- Правила проверяют без окон.
- Элементы — в STA-потоке.
- Часть поведения требует показанной формы.

**Дальше:** тесты не заметят, что приложение за день работы съедает память и дескрипторы. Об этом — [16 · Производительность и ресурсы](../16-performance-and-resources/basics.ru.md).

## Связанные материалы

- [C#: тестирование](../../../csharp/modules/16-testing-unit/basics.ru.md)

## Источники

- [xUnit v3 getting started](https://xunit.net/docs/getting-started/v3/getting-started)
- [Testing in .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/)
