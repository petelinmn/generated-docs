---
title: "Привязка данных: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 05-data-binding
part: 1
tags: [wpf, data-binding, inotifypropertychanged, value-converter]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Привязка данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Элементы и содержимое](../04-controls-and-content/basics.ru.md), [события в C#](../../../csharp/modules/09-delegates-events-lambdas/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

В [модуле 04](../04-controls-and-content/basics.ru.md) значения читались и записывались по одному: `CustomerBox.Text`, `Quantity.Value`. В карточке заказа **OrderDesk** таких полей десятки, и каждое изменение заказа пришлось бы переписывать в интерфейс вручную. **Привязка данных** (data binding) делает это сама. После модуля можно связать форму с объектом и понять, почему экран иногда «не обновляется».

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка). Каждый пример заменяет файлы `MainWindow`.

## Источник и цель

Привязка соединяет свойство обычного объекта (**источник**) со свойством элемента (**цель**). Это похоже на подписку: элемент не спрашивает «не изменилось ли?», а получает уведомление.

```mermaid
flowchart LR
    M["OrderViewModel.Customer"] -->|PropertyChanged| B["Binding"]
    B --> T["TextBox.Text"]
    T -->|"UpdateSourceTrigger"| B
    B --> M
```

Источник по умолчанию — `DataContext` элемента. Он **наследуется вниз по дереву**: достаточно задать его окну, и все вложенные элементы ищут свойства в этом объекте. Чтобы объект сообщал об изменениях, он реализует `INotifyPropertyChanged`: одно событие с именем изменившегося свойства.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="12">
        <TextBox x:Name="CustomerBox" Text="{Binding Customer, UpdateSourceTrigger=PropertyChanged}" />
        <TextBox x:Name="TotalBox" Text="{Binding Total}" />
        <TextBlock x:Name="SummaryText" Text="{Binding Summary}" />
    </StackPanel>
</Window>
```

`OrderViewModel.cs`:

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OrderDesk;

public class OrderViewModel : INotifyPropertyChanged
{
    private string _customer = "Anna";
    private decimal _total = 100m;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Customer
    {
        get => _customer;
        set
        {
            if (Set(ref _customer, value))
            {
                Notify(nameof(Summary));
            }
        }
    }

    public decimal Total
    {
        get => _total;
        set
        {
            if (Set(ref _total, value))
            {
                Notify(nameof(Summary));
            }
        }
    }

    public string Summary => FormattableString.Invariant($"{Customer}: {Total:F2} EUR");

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        Notify(name);
        return true;
    }

    private void Notify(string? name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private readonly OrderViewModel _order = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _order;

        Loaded += (_, _) =>
        {
            Show("start");

            _order.Total = 250m; // object -> UI
            Show("set in code");

            CustomerBox.Text = "Boris"; // UI -> object at once
            Show("typed customer");

            TotalBox.Text = "300"; // TextBox.Text updates the source on LostFocus
            Show("typed total");

            TotalBox.GetBindingExpression(TextBox.TextProperty).UpdateSource();
            Show("UpdateSource");
        };
    }

    private void Show(string step) =>
        Console.WriteLine($"{step,-15} box: {CustomerBox.Text}/{TotalBox.Text,-4} model: {_order.Summary,-18} label: {SummaryText.Text}");
}
```

```text
start           box: Anna/100  model: Anna: 100.00 EUR   label: Anna: 100.00 EUR
set in code     box: Anna/250  model: Anna: 250.00 EUR   label: Anna: 250.00 EUR
typed customer  box: Boris/250  model: Boris: 250.00 EUR  label: Boris: 250.00 EUR
typed total     box: Boris/300  model: Boris: 250.00 EUR  label: Boris: 250.00 EUR
UpdateSource    box: Boris/300  model: Boris: 300.00 EUR  label: Boris: 300.00 EUR
```

Разбор по строкам вывода:
- `start` — после загрузки поля и подпись показывают значения объекта.
- `set in code` — изменили объект, поле обновилось само: сработало `PropertyChanged`.
- `typed customer` — поле записало значение в объект сразу, потому что задано `UpdateSourceTrigger=PropertyChanged`.
- `typed total` — в поле уже `300`, а в модели `250`: у `TextBox.Text` значение по умолчанию — `LostFocus`, источник обновится, когда поле потеряет фокус.
- `UpdateSource` — запись в источник вызвана вручную.

`Summary` — вычисляемое свойство: у него нет сеттера, поэтому об его изменении сообщают сеттеры `Customer` и `Total`. Забытое такое уведомление — самая частая причина «экран не обновляется».

## Режимы привязки

| `Mode` | Направление | Пример |
|---|---|---|
| `OneTime` | один раз из источника | неизменный номер |
| `OneWay` | источник → цель | подпись |
| `TwoWay` | в обе стороны | поле ввода |
| `OneWayToSource` | цель → источник | передать значение элемента в модель |

Если `Mode` не задан, действует значение по умолчанию самого свойства: у `TextBox.Text` и `CheckBox.IsChecked` это `TwoWay`, у `TextBlock.Text` — `OneWay`.

## Списки

Уведомление о свойстве не помогает, когда меняется **содержимое** коллекции: ссылка на список осталась той же. Для этого есть `ObservableCollection<T>`: она сообщает о добавлении и удалении (`INotifyCollectionChanged`).

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="12">
        <ListBox x:Name="PlainList" ItemsSource="{Binding Plain}" />
        <ListBox x:Name="LiveList" ItemsSource="{Binding Live}" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Collections.ObjectModel;
using System.Windows;

namespace OrderDesk;

public class OrdersViewModel
{
    public List<string> Plain { get; } = ["ORD-1001"];
    public ObservableCollection<string> Live { get; } = ["ORD-1001"];
}

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var model = new OrdersViewModel();
        DataContext = model;

        ContentRendered += (_, _) =>
        {
            model.Plain.Add("ORD-1002");
            model.Live.Add("ORD-1002");
            UpdateLayout();
            Console.WriteLine($"List<T>: {model.Plain.Count} in model, rows shown: {Containers(PlainList)}");
            Console.WriteLine($"ObservableCollection<T>: {model.Live.Count} in model, rows shown: {Containers(LiveList)}");
        };
    }

    private static int Containers(System.Windows.Controls.ListBox list) =>
        Enumerable.Range(0, 2).Count(i => list.ItemContainerGenerator.ContainerFromIndex(i) is not null);
}
```

```text
List<T>: 2 in model, rows shown: 1
ObservableCollection<T>: 2 in model, rows shown: 2
```

Обе коллекции содержат два заказа, но список, привязанный к `List<T>`, показывает только первый.

## Когда использовать

Привязка нужна везде, где интерфейс отражает состояние объекта: формы, списки, доступность кнопок. Код в code-behind остаётся уместным для поведения самого интерфейса: фокус, анимация, прокрутка к строке.

| Способ | Плюс | Минус |
|---|---|---|
| привязка | синхронизация автоматически, модель не знает об интерфейсе | ошибки в пути не дают исключений |
| присваивание в коде | видно каждое действие | легко забыть обновить |
| [Blazor](../../../blazor/modules/03-data-binding-and-events/basics.ru.md) `@bind` | то же в вебе | перерисовка компонента вместо подписки на свойство |

## Попробуйте сами

<details><summary>Убрать <code>Notify(nameof(Summary))</code> из сеттера <code>Total</code>. Что изменится в выводе?</summary>

Модель считает новую сумму, а подпись `label` продолжает показывать старую, пока не изменится `Customer`.

</details>

<details><summary>Заменить <code>LiveList</code> на новый список: присвоить свойству другую <code>ObservableCollection</code>. Обновится ли интерфейс?</summary>

Только если свойство сообщает о замене через `PropertyChanged`. Коллекция уведомляет о своих элементах, а не о том, что её саму подменили.

</details>

## Ошибки новичка

- ❌ Обычные поля вместо свойств → ✅ привязка работает только со свойствами.
- ❌ Ожидать обновления от `List<T>` → ✅ `ObservableCollection<T>`.
- ❌ Забыть уведомление для вычисляемого свойства → ✅ сообщать о нём из всех сеттеров, от которых оно зависит.

## Итоги

- `Binding` связывает свойство элемента с путём в `DataContext`.
- Изменения источника доходят через `INotifyPropertyChanged` и `INotifyCollectionChanged`.
- Направление задаёт `Mode`, момент записи в источник — `UpdateSourceTrigger`.
- `TextBox.Text` по умолчанию пишет в источник при потере фокуса.

**Дальше:** данные связаны, а нажатия кнопок всё ещё обрабатываются в code-behind. Как вынести и их — [06 · MVVM и команды](../06-mvvm-and-commands/basics.ru.md).

## Связанные материалы

- [Windows Forms: привязка данных](../../../winforms/modules/06-data-binding/basics.ru.md)
- [События в C#](../../../csharp/modules/09-delegates-events-lambdas/basics.ru.md)
- [Коллекции в C#](../../../csharp/modules/06a-collections-catalog/basics.ru.md)

## Источники

- [Data binding overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/)
- [INotifyPropertyChanged](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.inotifypropertychanged)
