---
title: "MVVM и команды: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 06-mvvm-and-commands
part: 1
tags: [wpf, mvvm, icommand, view-model, command]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# MVVM и команды: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · Привязка данных](../05-data-binding/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

После [модуля 05](../05-data-binding/basics.ru.md) данные карточки заказа живут в объекте, но нажатия по-прежнему обрабатываются в code-behind. Правило «кнопка доступна, только когда имя клиента не пустое» оказывается размазанным по обработчикам окна, и проверить его без запуска окна нельзя. Модуль показывает, как вынести действия в тот же объект, что и данные, и получить логику экрана, проверяемую без интерфейса.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## MVVM

**MVVM** (Model–View–ViewModel) делит экран на три части. **Модель** — предметные объекты и правила. **Представление** (view) — разметка. **Модель представления** (view model) — объект, хранящий состояние экрана и его действия. Аналогия — пульт и телевизор: кнопки пульта ничего не знают о внутренностях, они посылают команды.

```mermaid
flowchart LR
    V["View (XAML)"] -->|"Binding, Command"| VM["ViewModel"]
    VM -->|PropertyChanged| V
    VM --> M["Model / services"]
```

Стрелок от модели представления к кнопкам и полям нет: она не знает об элементах.

## Команда

**Команда** — объект с интерфейсом `ICommand`: `Execute` выполняет действие, `CanExecute` говорит, доступно ли оно, событие `CanExecuteChanged` просит спросить ещё раз. Кнопка с `Command` сама вызывает `Execute` и сама отключается. Интерфейс в WPF есть, а готовой простой реализации нет, поэтому пишут маленький класс `RelayCommand`.

`RelayCommand.cs`:

```csharp
using System.Windows.Input;

namespace OrderDesk;

public class RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null) : ICommand
{
    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => canExecute?.Invoke(parameter) ?? true;

    public void Execute(object? parameter) => execute(parameter);

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
```

`OrdersViewModel.cs`:

```csharp
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace OrderDesk;

public class OrdersViewModel : INotifyPropertyChanged
{
    private string _newCustomer = "";
    private int _lastNumber = 1000;

    public OrdersViewModel() =>
        AddCommand = new RelayCommand(_ => Add(), _ => NewCustomer.Trim().Length > 0);

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<string> Orders { get; } = [];

    public RelayCommand AddCommand { get; }

    public string NewCustomer
    {
        get => _newCustomer;
        set
        {
            _newCustomer = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NewCustomer)));
            AddCommand.RaiseCanExecuteChanged();
        }
    }

    private void Add()
    {
        Orders.Add($"ORD-{++_lastNumber}: {NewCustomer.Trim()}");
        NewCustomer = "";
    }
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="12">
        <TextBox x:Name="CustomerBox" Text="{Binding NewCustomer, UpdateSourceTrigger=PropertyChanged}" />
        <Button x:Name="AddButton" Content="Add order" Command="{Binding AddCommand}" />
        <ListBox ItemsSource="{Binding Orders}" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var model = new OrdersViewModel();
        DataContext = model;

        Loaded += (_, _) =>
        {
            Console.WriteLine($"Empty box: button enabled = {AddButton.IsEnabled}");
            CustomerBox.Text = "Anna";
            Console.WriteLine($"Typed name: button enabled = {AddButton.IsEnabled}");
            AddButton.Command.Execute(null);
            Console.WriteLine($"Added: {string.Join("; ", model.Orders)}");
            Console.WriteLine($"After adding: box \"{CustomerBox.Text}\", button enabled = {AddButton.IsEnabled}");
        };
    }
}
```

```text
Empty box: button enabled = False
Typed name: button enabled = True
Added: ORD-1001: Anna
After adding: box "", button enabled = False
```

- При пустом поле `CanExecute` вернул `false`, и кнопка отключилась без единой строки в окне.
- Ввод имени изменил свойство, сеттер вызвал `RaiseCanExecuteChanged`, и кнопка включилась.
- Команда добавила заказ и очистила имя — поле обновилось по привязке, кнопка снова отключилась.

Code-behind здесь нужен только для демонстрации: в нём задаётся `DataContext` и имитируются действия.

## Проверка без окна

Модель представления — обычный класс. Её можно выполнить в консольной программе или тесте ([модуль 18](../18-testing/basics.ru.md)). Проект с `UseWPF`, файлы `RelayCommand.cs`, `OrdersViewModel.cs` и `Program.cs`:

`Program.cs`:

```csharp
using OrderDesk;

var model = new OrdersViewModel();
Console.WriteLine($"Can add with empty name: {model.AddCommand.CanExecute(null)}");

model.NewCustomer = "  Anna ";
model.AddCommand.Execute(null);

Console.WriteLine($"Orders: {string.Join("; ", model.Orders)}");
Console.WriteLine($"Name cleared: {model.NewCustomer.Length == 0}");
```

```text
Can add with empty name: False
Orders: ORD-1001: Anna
Name cleared: True
```

Ни одно окно не создавалось, а всё поведение экрана проверено.

## Когда использовать

**Подходит:** формы с состоянием и правилами, приложения, которые будут расти и тестироваться. **Избыточно:** маленькая утилита с двумя кнопками или поведение самого элемента.

| Подход | Где логика | Тестирование |
|---|---|---|
| code-behind | в окне | только через интерфейс |
| MVVM | в модели представления | обычные модульные тесты |
| MVP, MVC | презентер или контроллер управляет представлением | тесты с подменой представления |

Шаблонный код `INotifyPropertyChanged` и команд можно генерировать библиотекой CommunityToolkit.Mvvm ([модуль 19](../19-application-architecture/basics.ru.md)). Паттерны разобраны в треке [проектирования ПО](../../../software-design/modules/10-architectural-patterns/basics.ru.md).

## Попробуйте сами

<details><summary>Убрать <code>RaiseCanExecuteChanged</code> из сеттера <code>NewCustomer</code>. Что будет с кнопкой?</summary>

Она останется отключённой: кнопка спросила `CanExecute` один раз и не знает, что условие изменилось.

</details>

<details><summary>Почему <code>AddCommand</code> — свойство, а не поле?</summary>

Привязка работает только со свойствами.

</details>

## Ошибки новичка

- ❌ Модель представления обращается к элементам (`window.CustomerBox`) → ✅ только свойства и команды.
- ❌ Забыть уведомить об изменении условия → ✅ `RaiseCanExecuteChanged`.
- ❌ Создавать новую команду в геттере → ✅ одна команда на всё время жизни объекта.

## Итоги

- Модель представления хранит состояние и действия экрана и не знает об элементах.
- Команда объединяет действие и его доступность.
- Изменение условия нужно объявить через `CanExecuteChanged`.
- Логика экрана проверяется без окна.

**Дальше:** базовые инструменты есть. Почему свойства элементов ведут себя «умнее» обычных — наследуются, анимируются, берут значения из стилей, — объясняет [07 · Свойства зависимости](../07-dependency-properties/basics.ru.md).

## Связанные материалы

- [Windows Forms: архитектура приложения](../../../winforms/modules/14-application-architecture/basics.ru.md)
- [Архитектурные паттерны](../../../software-design/modules/10-architectural-patterns/basics.ru.md)
- [Паттерн Command](../../../software-design/modules/05-behavioral-patterns-1/basics.ru.md)

## Источники

- [Commanding overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/commanding-overview)
- [ICommand](https://learn.microsoft.com/en-us/dotnet/api/system.windows.input.icommand)
