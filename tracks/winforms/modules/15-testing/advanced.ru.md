---
title: "Тестирование: продвинутая теория"
lang: ru
track: winforms
kind: module
doc: advanced
slug: 15-testing
part: 3
tags: [winforms, testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Тестирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Асинхронные операции

Обработчик с `await` возвращается в UI-поток через очередь сообщений. Без цикла сообщений продолжение не выполнится, поэтому помощник запускает `Application.Run`. Вместо задержек тест управляет моментом завершения через `TaskCompletionSource`.

`Tests.cs`:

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

```text
OrderDesk.Tests  Total: 2, Errors: 0, Failed: 0, Skipped: 0, Not Run: 0
```

- Тест видит промежуточное состояние «кнопка отключена», потому что сам решает, когда загрузка закончится.
- Обработчик сохраняет задачу в `Loading`: ждать `async void` напрямую нельзя.
- `Join` с таймаутом превращает зависание в понятное падение.
- `AccessibilityObject.Name` — то имя, по которому элемент найдут программы чтения с экрана и UI Automation; знак `&` в него не входит.

## Тесты через UI Automation

Сквозной тест запускает `.exe` и управляет окном через UI Automation: библиотека FlaUI или Appium с Windows-драйвером. Элементы ищут по `Name` (становится AutomationId) и доступному имени. Нужна машина с разблокированным рабочим столом.

## Лучшие практики

- Пирамида: много тестов логики, мало тестов окна.
- Задавать элементам `Name`.
- Диалоги и `MessageBox` прятать за интерфейсом, иначе тест зависнет.
- Не зависеть от темы, DPI и языка машины.

## Частые ошибки

- ❌ Модальное окно внутри теста.
- ❌ Общий статический объект между тестами.
- ❌ Проверки точных размеров элементов.

## Сравнение с другими треками

В WPF тесты элементов тоже требуют STA и диспетчера; в веб-приложениях поведение проверяют браузерными инструментами без такого ограничения.

## Связанные материалы

- [10 · Потоки и асинхронность](../10-threading-and-async/expert.ru.md)

## Источники

- [UI Automation overview](https://learn.microsoft.com/en-us/dotnet/framework/ui-automation/ui-automation-overview)
- [FlaUI](https://github.com/FlaUI/FlaUI)
