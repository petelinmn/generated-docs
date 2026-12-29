---
title: "Первое приложение: продвинутая теория"
lang: ru
track: winforms
kind: module
doc: advanced
slug: 01-first-app
part: 1
tags: [winforms, form, message-loop, form-lifecycle, sta]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Первое приложение: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Отмена закрытия

Пока данные не сохранены, закрытие отменяют: `FormClosing` и метод `OnFormClosing` получают аргумент со свойством `Cancel`. В своём классе формы удобнее переопределить метод, чем подписываться на собственное событие.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private bool _unsaved = true;

    public MainForm()
    {
        Text = "Order desk";
        Shown += (_, _) =>
        {
            Close();
            Console.WriteLine($"after first Close: visible={Visible}");
            _unsaved = false;
            Close();
        };
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        e.Cancel = _unsaved;
        Console.WriteLine($"OnFormClosing: reason={e.CloseReason}, cancel={e.Cancel}");
    }
}
```

```text
OnFormClosing: reason=UserClosing, cancel=True
after first Close: visible=True
OnFormClosing: reason=UserClosing, cancel=False
```

- `base.OnFormClosing(e)` обязателен: он поднимает событие для внешних подписчиков.
- `CloseReason` различает, кто закрывает: пользователь, диспетчер задач, завершение сеанса Windows (`WindowsShutDown`). Не отменяйте закрытие при завершении сеанса без крайней нужды.

## Несколько окон и ApplicationContext

`Application.Run(form)` заканчивается вместе с этой формой. Если приложение должно жить, пока открыто **любое** из окон, или стартовать вовсе без окна (значок в трее), передают `ApplicationContext`: он сам решает, когда вызвать `ExitThread`.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm(string title)
    {
        Text = title;
        Shown += (_, _) => Close();
        FormClosed += (_, _) => Console.WriteLine($"{Text} closed");
    }
}

public class DeskContext : ApplicationContext
{
    private int _open;

    public DeskContext()
    {
        foreach (var title in new[] { "Orders", "Customers" })
        {
            var form = new MainForm(title);
            form.FormClosed += (_, _) =>
            {
                if (--_open == 0)
                {
                    Console.WriteLine("last window closed, leaving the message loop");
                    ExitThread();
                }
            };
            _open++;
            form.Show();
        }
    }
}
```

```csharp
namespace OrderDesk;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new DeskContext());
        Console.WriteLine("Run returned");
    }
}
```

```text
Orders closed
Customers closed
last window closed, leaving the message loop
Run returned
```

## Необработанные исключения

Исключение из обработчика события не роняет приложение сразу: WinForms перехватывает его в цикле сообщений и по умолчанию показывает диалог с предложением продолжить. Своё поведение задаёт `Application.ThreadException`.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var save = new Button { Text = "Save", Location = new Point(12, 12) };
        save.Click += (_, _) => throw new InvalidOperationException("Disk is full");
        Controls.Add(save);

        Shown += (_, _) =>
        {
            save.PerformClick();
            Console.WriteLine($"still running: {Visible}");
        };
    }
}
```

```csharp
namespace OrderDesk;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, e) =>
            Console.WriteLine($"ThreadException: {e.Exception.Message}");
        Application.Run(new MainForm());
    }
}
```

```text
ThreadException: Disk is full
```

- Строка `still running` не напечаталась: исключение прервало остаток обработчика `Shown`.
- Приложение продолжает работать, но его состояние может быть испорчено. Для неизвестной ошибки безопаснее записать её и завершить программу.
- `ThreadException` касается только UI-потоков. Для остальных есть `AppDomain.CurrentDomain.UnhandledException`, для забытых задач — `TaskScheduler.UnobservedTaskException`.

## Настройки запуска в проекте

`ApplicationConfiguration.Initialize()` строится по свойствам проекта:

```xml
<PropertyGroup>
  <ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>
  <ApplicationVisualStyles>true</ApplicationVisualStyles>
  <ApplicationUseCompatibleTextRendering>false</ApplicationUseCompatibleTextRendering>
  <ApplicationDefaultFont>Segoe UI, 10pt</ApplicationDefaultFont>
</PropertyGroup>
```

По умолчанию режим DPI — `SystemAware`, visual styles включены. С .NET 10 тёмную тему включает вызов `Application.SetColorMode(SystemColorMode.Dark)` (или `System`) до создания окон.

## Лучшие практики

- Конструктор — только сборка окна; загрузку данных — в `Load` или `Shown`.
- Обработчики запуска с `await` оборачивать в `try/catch`.
- Обработчики необработанных исключений настраивать в `Main` до `Run`.

## Частые ошибки

- ❌ `Environment.Exit` вместо `Close` — события закрытия не приходят.
- ❌ Скрыть главную форму и считать, что приложение закрылось.
- ❌ Проглатывать исключения в `ThreadException`.

## Сравнение с другими треками

В [WPF](../../../wpf/modules/01-first-app/advanced.ru.md) за конец приложения отвечает `ShutdownMode`, в WinForms — главная форма или `ApplicationContext`.

## Связанные материалы

- [05 · Окна и диалоги](../05-forms-and-dialogs/advanced.ru.md)

## Источники

- [ApplicationContext](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.applicationcontext)
- [Application.ThreadException](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.application.threadexception)
- [What's new in Windows Forms for .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/whats-new/net100)
