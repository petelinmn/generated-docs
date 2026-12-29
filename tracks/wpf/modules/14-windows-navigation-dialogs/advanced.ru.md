---
title: "Окна, навигация и диалоги: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 14-windows-navigation-dialogs
part: 2
tags: [wpf, window, dialog, navigation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Окна, навигация и диалоги: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Отмена закрытия

Событие `Closing` позволяет отменить закрытие, например при несохранённых данных.

`MainWindow.xaml.cs`:

```csharp
using System.ComponentModel;
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private bool _unsaved = true;

    public MainWindow()
    {
        InitializeComponent();
        Closing += OnClosing;
        Closed += (_, _) => Console.WriteLine("Closed");
        ContentRendered += (_, _) =>
        {
            Close();
            Console.WriteLine($"after first Close: visible={IsVisible}");
            _unsaved = false;
            Close();
        };
    }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        e.Cancel = _unsaved;
        Console.WriteLine($"Closing, cancel={e.Cancel}");
    }
}
```

```text
Closing, cancel=True
after first Close: visible=True
Closing, cancel=False
Closed
```

`Closed` приходит только после неотменённого закрытия. `Closing` — синхронное событие: `await` перед `e.Cancel = true` не поможет, поэтому сначала отменяют, потом спрашивают асинхронно и закрывают повторно.

## Системные диалоги

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using Microsoft.Win32;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var dialog = new OpenFileDialog { Filter = "CSV files|*.csv|All files|*.*", Multiselect = true };
        Console.WriteLine($"FileName='{dialog.FileName}', filter index={dialog.FilterIndex}");
        var folder = new OpenFolderDialog { Title = "Export folder" };
        Console.WriteLine($"FolderName='{folder.FolderName}'");
        foreach (var buttons in Enum.GetValues<MessageBoxButton>())
            Console.WriteLine($"{(int)buttons} {buttons}");
    }
}
```

```text
FileName='', filter index=1
FolderName=''
0 OK
1 OKCancel
2 AbortRetryIgnore
3 YesNoCancel
4 YesNo
5 RetryCancel
6 CancelTryContinue
```

`ShowDialog()` этих диалогов возвращает `bool?`; имя читают из `FileName`, `FileNames` или `FolderName`. `OpenFolderDialog` появился в .NET 8. В .NET 10 `MessageBoxButton` пополнился `AbortRetryIgnore`, `RetryCancel` и `CancelTryContinue`.

## Frame and Page

Для переходов «как в браузере» есть `Frame` и `Page` с журналом навигации.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Frame x:Name="Host" NavigationUIVisibility="Hidden" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace OrderDesk;

public class ListPage : Page
{
    public ListPage() => Title = "Orders";
}

public class DetailsPage : Page
{
    public DetailsPage() => Title = "Details";
}

public partial class MainWindow : Window
{
    private readonly Queue<Action> _steps = new();

    public MainWindow()
    {
        InitializeComponent();
        Host.Navigated += (_, e) =>
        {
            Console.WriteLine($"navigated: {((Page)e.Content).Title}, CanGoBack={Host.CanGoBack}");
            if (_steps.TryDequeue(out var next))
                Dispatcher.BeginInvoke(next);
        };
        _steps.Enqueue(() => Host.Navigate(new DetailsPage()));
        _steps.Enqueue(() => Host.GoBack());
        Host.Navigate(new ListPage());
    }
}
```

```text
navigated: Orders, CanGoBack=False
navigated: Details, CanGoBack=True
navigated: Orders, CanGoBack=False
```

Навигация асинхронна: `Navigate` только ставит переход в очередь, результат виден в `Navigated`. Многие MVVM-приложения обходятся без `Page`: `ContentControl` привязан к свойству «текущая view model», а вид выбирается неявным [`DataTemplate`](../10-templates/basics.ru.md).

## Диалоги и MVVM

View model не должна создавать окна: её нельзя будет тестировать. Диалоги прячут за интерфейсом.

```csharp
public interface IDialogService
{
    bool Confirm(string question);
    string? PickExportFile();
}
```

Реализация живёт в проекте приложения и вызывает `MessageBox` и `SaveFileDialog`, а тест подставляет свою.

## Лучшие практики

- Всегда задавать `Owner`.
- `SizeToContent` для диалогов вместо фиксированных размеров.
- Один способ навигации на приложение.

## Частые ошибки

- ❌ `await` в `Closing` без отмены.
- ❌ `Frame` с `Page` ради двух экранов.
- ❌ `MessageBox` из view model.

## Сравнение с другими треками

Сервис диалогов — обычная инверсия зависимостей из [software design](../../../software-design/overview.ru.md).

## Связанные материалы

- [19 · Архитектура приложения](../19-application-architecture/advanced.ru.md)

## Источники

- [Window.Closing](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window.closing)
- [Navigation overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/app-development/navigation-overview)
- [What's new in WPF for .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/whats-new/net100)
- [What's new in WPF for .NET 8](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/whats-new/net80)
