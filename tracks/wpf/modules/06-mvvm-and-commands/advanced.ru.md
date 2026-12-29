---
title: "MVVM и команды: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 06-mvvm-and-commands
part: 1
tags: [wpf, mvvm, icommand, view-model, command]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# MVVM и команды: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Маршрутизируемые команды и горячие клавиши

Кроме своих `ICommand`, в WPF есть **маршрутизируемые команды** (`RoutedCommand`): `ApplicationCommands.Copy`, `New`, `Save` и другие. Сама команда не знает, что делать: при выполнении событие идёт по дереву от элемента-цели, и его обрабатывает `CommandBinding`. Многие элементы уже содержат такие привязки: `TextBox` умеет `Copy` и `Paste`. `KeyBinding` связывает клавиши с любой командой.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.CommandBindings>
        <CommandBinding Command="ApplicationCommands.New" Executed="OnNew" CanExecute="OnCanNew" />
    </Window.CommandBindings>
    <Window.InputBindings>
        <KeyBinding Key="F5" Command="{Binding RefreshCommand}" />
    </Window.InputBindings>
    <StackPanel Margin="12">
        <Button x:Name="NewButton" Command="ApplicationCommands.New" />
        <Button x:Name="CopyButton" Command="ApplicationCommands.Copy" />
        <TextBox x:Name="Comment" Text="fragile" />
        <Button x:Name="OpenButton" Content="Open" Command="{Binding OpenCommand}" CommandParameter="ORD-1001" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Input;

namespace OrderDesk;

public class ShellViewModel
{
    public RelayCommand RefreshCommand { get; } = new(_ => Console.WriteLine("Refresh"));

    public RelayCommand OpenCommand { get; } = new(number => Console.WriteLine($"Open {number}"));
}

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new ShellViewModel();

        ContentRendered += (_, _) =>
        {
            Console.WriteLine($"New: content = \"{NewButton.Content}\", enabled = {NewButton.IsEnabled}");
            ((RoutedCommand)NewButton.Command).Execute(null, NewButton);

            Console.WriteLine($"Copy without selection: {ApplicationCommands.Copy.CanExecute(null, Comment)}");
            Comment.SelectAll();
            Console.WriteLine($"Copy with selection: {ApplicationCommands.Copy.CanExecute(null, Comment)}");

            OpenButton.Command.Execute(OpenButton.CommandParameter);
            var key = (KeyBinding)InputBindings[0];
            Console.WriteLine($"Key binding: {key.Key}, command bound = {key.Command is not null}");
            key.Command!.Execute(null);
        };
    }

    private void OnCanNew(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;

    private void OnNew(object sender, ExecutedRoutedEventArgs e) => Console.WriteLine("New order");
}
```

```text
New: content = "", enabled = True
New order
Copy without selection: False
Copy with selection: True
Open ORD-1001
Key binding: F5, command bound = True
Refresh
```

- Кнопка `NewButton` пуста: подпись команды (`Text`) подставляет в себя только `MenuItem`, а кнопке `Content` задают самостоятельно.
- Доступность `Copy` определяет поле ввода: без выделения копировать нечего.
- `CommandParameter` передаётся в `Execute` и `CanExecute`.
- `KeyBinding` привязывается к команде модели представления: `InputBindings` наследуют контекст окна.

## Уведомление о доступности

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Button x:Name="PayButton" Content="Pay" Command="{Binding PayCommand}" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public class PayViewModel
{
    public bool HasOrder { get; set; }

    public RelayCommand PayCommand { get; }

    public PayViewModel() => PayCommand = new RelayCommand(_ => { }, _ => HasOrder);
}

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var model = new PayViewModel();
        DataContext = model;

        ContentRendered += (_, _) =>
        {
            model.HasOrder = true;
            Console.WriteLine($"Condition changed, no notification: {PayButton.IsEnabled}");
            model.PayCommand.RaiseCanExecuteChanged();
            Console.WriteLine($"After RaiseCanExecuteChanged: {PayButton.IsEnabled}");
        };
    }
}
```

```text
Condition changed, no notification: False
After RaiseCanExecuteChanged: True
```

Другой распространённый вариант `RelayCommand` перенаправляет событие в `CommandManager.RequerySuggested`:

```csharp
public event EventHandler? CanExecuteChanged
{
    add => CommandManager.RequerySuggested += value;
    remove => CommandManager.RequerySuggested -= value;
}
```

Тогда WPF сам переспрашивает все команды после ввода и смены фокуса. Это удобно, но проверка выполняется часто, а изменения, произошедшие без участия пользователя (ответ сервера), требуют `CommandManager.InvalidateRequerySuggested()`.

## Асинхронные команды

`ICommand.Execute` возвращает `void`, поэтому асинхронная команда — это `async void` с двумя обязанностями: не дать запустить себя повторно и не потерять исключение.

```csharp
public class AsyncCommand(Func<Task> execute) : ICommand
{
    private bool _isRunning;

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => !_isRunning;

    public async void Execute(object? parameter)
    {
        _isRunning = true;
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        try
        {
            await execute();
        }
        finally
        {
            _isRunning = false;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
```

Готовая реализация с отменой и свойством `IsRunning` — `AsyncRelayCommand` из CommunityToolkit.Mvvm ([модуль 19](../19-application-architecture/advanced.ru.md)).

## Лучшие практики

- Диалоги и навигацию вызывать из модели представления через интерфейс сервиса ([модуль 14](../14-windows-navigation-dialogs/advanced.ru.md)).
- Одна модель представления на экран, а не на всё приложение.
- Маршрутизируемые команды — для действий редактирования, свои — для логики приложения.

## Частые ошибки

- ❌ `MessageBox.Show` в модели представления → ✅ сервис диалогов: иначе тест зависнет на окне.
- ❌ Асинхронная команда без защиты от повторного запуска → ✅ флаг выполнения.
- ❌ Тяжёлый `CanExecute` → ✅ он вызывается часто и должен быть дешёвым.

## Связанные материалы

- [08 · События и ввод](../08-routed-events-and-input/advanced.ru.md)
- [13 · Потоки и асинхронность](../13-threading-and-async/advanced.ru.md)

## Источники

- [CommandManager.RequerySuggested](https://learn.microsoft.com/en-us/dotnet/api/system.windows.input.commandmanager.requerysuggested)
- [Input overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/input-overview)
