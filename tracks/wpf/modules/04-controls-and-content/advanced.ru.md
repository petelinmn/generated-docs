---
title: "Элементы и содержимое: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 04-controls-and-content
part: 1
tags: [wpf, controls, content-model]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Элементы и содержимое: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Всплывающее SelectionChanged

События в WPF поднимаются по дереву от источника к корню ([модуль 08](../08-routed-events-and-input/basics.ru.md)). `SelectionChanged` есть и у `ComboBox`, и у `TabControl`, поэтому обработчик вкладок получает и события списка внутри вкладки.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <TabControl x:Name="Tabs" SelectionChanged="OnTabChanged">
        <TabItem Header="Order">
            <ComboBox x:Name="StatusBox" VerticalAlignment="Top">
                <ComboBoxItem Content="New" />
                <ComboBoxItem Content="Paid" />
            </ComboBox>
        </TabItem>
        <TabItem Header="Lines" />
    </TabControl>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            Console.WriteLine("--- choosing a status");
            StatusBox.SelectedIndex = 1;
            Console.WriteLine("--- switching the tab");
            Tabs.SelectedIndex = 1;
        };
    }

    private void OnTabChanged(object sender, SelectionChangedEventArgs e) =>
        Console.WriteLine($"TabControl handler: source = {e.OriginalSource.GetType().Name}, own = {e.OriginalSource == Tabs}");
}
```

```text
TabControl handler: source = TabControl, own = True
--- choosing a status
TabControl handler: source = ComboBox, own = False
--- switching the tab
TabControl handler: source = TabControl, own = True
```

Первая строка вывода — выбор первой вкладки при загрузке. Загрузка данных по такому событию выполнялась бы при каждом выборе статуса. Решение — проверить источник: `if (e.OriginalSource != Tabs) return;`, а лучше привязать `SelectedItem` к свойству модели.

## DataGrid

`DataGrid` с `AutoGenerateColumns="True"` (по умолчанию) создаёт столбец на каждое открытое свойство и выбирает тип столбца по типу свойства.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <DataGrid x:Name="Grid1" IsReadOnly="True" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public record OrderRow(string Number, string Customer, decimal Total, bool Paid);

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Grid1.ItemsSource = new[]
        {
            new OrderRow("ORD-1001", "Anna", 99.90m, true),
            new OrderRow("ORD-1002", "Boris", 15m, false),
        };

        ContentRendered += (_, _) =>
        {
            foreach (var column in Grid1.Columns)
            {
                Console.WriteLine($"{column.Header}: {column.GetType().Name}");
            }
        };
    }
}
```

```text
Number: DataGridTextColumn
Customer: DataGridTextColumn
Total: DataGridTextColumn
Paid: DataGridCheckBoxColumn
```

В настоящих окнах автогенерацию отключают и описывают столбцы явно: так задаются порядок, заголовки и формат, а новое служебное свойство модели не появится в интерфейсе само. Явные столбцы — `DataGridTextColumn`, `DataGridCheckBoxColumn`, `DataGridComboBoxColumn`, `DataGridTemplateColumn`.

## Выбор в списках

| Свойство | Что даёт |
|---|---|
| `SelectedItem` | выбранный объект целиком |
| `SelectedIndex` | номер, −1 без выбора |
| `SelectedValue` + `SelectedValuePath` | одно свойство выбранного объекта |
| `DisplayMemberPath` | какое свойство показывать в строке |
| `SelectionMode`, `SelectedItems` | множественный выбор в `ListBox` |

## Лучшие практики

- Подписывать поля через `Label Target` или `AutomationProperties.Name`: это помогает и экранным дикторам, и UI-тестам.
- Задавать порядок обхода клавишей Tab расположением в разметке, а не только `TabIndex`.
- Отмечать кнопку по умолчанию `IsDefault`, а отмену — `IsCancel`.

## Частые ошибки

- ❌ Обработчик `SelectionChanged` без проверки источника → ✅ `OriginalSource` или привязка.
- ❌ Заполнять `Items` вручную и задавать `ItemsSource` → ✅ что-то одно, иначе исключение.
- ❌ Оставить автогенерацию столбцов в рабочем окне → ✅ явные столбцы.

## Сравнение с другими треками

В [React](../../../react/overview.ru.md) то же «любое содержимое» выражается свойством `children`. В HTML кнопка тоже принимает вложенную разметку, но не произвольный объект.

## Связанные материалы

- [11 · Списки и коллекции](../11-items-and-collections/basics.ru.md)
- [03 · Компоновка](../03-layout/advanced.ru.md)

## Источники

- [DataGrid](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/datagrid)
- [Selector.SelectionChanged](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.primitives.selector.selectionchanged)
