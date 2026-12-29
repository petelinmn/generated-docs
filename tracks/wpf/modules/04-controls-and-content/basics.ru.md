---
title: "Элементы и содержимое: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 04-controls-and-content
part: 1
tags: [wpf, controls, content-model]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Элементы и содержимое: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Компоновка](../03-layout/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Панели из [модуля 03](../03-layout/basics.ru.md) расставляют элементы, но сами ничего не показывают. Карточка заказа **OrderDesk** состоит из надписей, полей, флажков, списков и кнопок. Модуль объясняет, что такое элемент управления, что можно положить внутрь него и как прочитать значение, выбранное пользователем.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка). Каждый пример заменяет файлы `MainWindow`; запуск — `dotnet run`.

## Модель содержимого

**Элемент управления** (control) — элемент, с которым пользователь взаимодействует и внешний вид которого задан шаблоном. Главное отличие WPF от старых библиотек: кнопка не «кнопка с текстом», а рамка для **любого содержимого**. Это похоже на конверт: внутрь кладут лист, фотографию или другой конверт.

```mermaid
flowchart TD
    C["Control"] --> CC["ContentControl: Content (1 object)"]
    C --> IC["ItemsControl: Items (many objects)"]
    CC --> B["Button, CheckBox, Label, Window"]
    CC --> H["GroupBox, Expander, TabItem: Header + Content"]
    IC --> L["ListBox, ComboBox, TabControl, Menu, DataGrid"]
```

Что происходит с содержимым, зависит от его типа: элемент интерфейса показывается как есть, любой другой объект превращается в текст вызовом `ToString()`. Как показать объект красиво, объясняют [шаблоны данных](../10-templates/basics.ru.md).

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="12">
        <Button x:Name="TextButton" Content="Pay" />
        <Button x:Name="ObjectButton" />
        <Button x:Name="PanelButton">
            <StackPanel Orientation="Horizontal">
                <Ellipse Width="10" Height="10" Fill="Green" Margin="0,0,6,0" />
                <TextBlock Text="Ship" />
            </StackPanel>
        </Button>
        <TextBlock x:Name="Rich">Order <Bold>ORD-1001</Bold> is <Run Foreground="Green">paid</Run></TextBlock>
        <GroupBox Header="Delivery">
            <TextBlock Text="Courier" />
        </GroupBox>
        <Expander Header="History" x:Name="History">
            <TextBlock Text="Created yesterday" />
        </Expander>
    </StackPanel>
</Window>
```

`Order.cs`:

```csharp
namespace OrderDesk;

public class Order
{
    public string Number { get; set; } = "";
    public decimal Total { get; set; }
}
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ObjectButton.Content = new Order { Number = "ORD-1001", Total = 99.90m };

        ContentRendered += (_, _) =>
        {
            Show("TextButton", TextButton.Content);
            Show("ObjectButton", ObjectButton.Content);
            Show("PanelButton", PanelButton.Content);
            Console.WriteLine($"ObjectButton displays: {FindText(ObjectButton)}");
            Console.WriteLine($"Rich inlines: {string.Join(", ", Rich.Inlines.Select(i => i.GetType().Name))}");
            Console.WriteLine($"Expander expanded: {History.IsExpanded}");
        };
    }

    private static void Show(string name, object content) =>
        Console.WriteLine($"{name}.Content: {content.GetType().Name}");

    private static string? FindText(DependencyObject node)
    {
        if (node is TextBlock text)
        {
            return text.Text;
        }

        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++)
        {
            if (FindText(VisualTreeHelper.GetChild(node, i)) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}
```

```text
TextButton.Content: String
ObjectButton.Content: Order
PanelButton.Content: StackPanel
ObjectButton displays: OrderDesk.Order
Rich inlines: Run, Bold, Run, Run
Expander expanded: False
```

- Три кнопки получили три разных содержимого: строку, объект и панель с кружком и подписью.
- Объект `Order` без шаблона показан именем типа `OrderDesk.Order`. Такая надпись в интерфейсе — признак забытого `ToString` или шаблона.
- `TextBlock` хранит не строку, а список **встроенных элементов** (inlines): обычный текст — `Run`, жирный — `Bold`. Поэтому часть фразы можно оформить отдельно.
- `GroupBox` и `Expander` имеют два содержимого: заголовок `Header` и тело `Content`. `Expander` по умолчанию свёрнут.

## Ввод и выбор

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="420">
    <StackPanel Margin="12">
        <CheckBox x:Name="GiftBox" Content="_Gift wrap" />
        <CheckBox x:Name="MixedBox" Content="All lines" IsThreeState="True" IsChecked="{x:Null}" />
        <RadioButton x:Name="Courier" GroupName="delivery" Content="Courier" IsChecked="True" />
        <RadioButton x:Name="Pickup" GroupName="delivery" Content="Pickup" />
        <ComboBox x:Name="StatusBox" SelectedValuePath="Tag">
            <ComboBoxItem Content="New order" Tag="new" />
            <ComboBoxItem Content="Paid order" Tag="paid" />
        </ComboBox>
        <Slider x:Name="Quantity" Minimum="1" Maximum="10" TickFrequency="1" IsSnapToTickEnabled="True" />
        <DatePicker x:Name="ShipDate" />
        <TextBox x:Name="Comment" MaxLength="10" CharacterCasing="Upper" />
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
        Loaded += (_, _) =>
        {
            Console.WriteLine($"Gift: {GiftBox.IsChecked}, mixed: {MixedBox.IsChecked?.ToString() ?? "null"}");
            Pickup.IsChecked = true;
            Console.WriteLine($"Courier: {Courier.IsChecked}, Pickup: {Pickup.IsChecked}");
            Console.WriteLine($"Status before: {StatusBox.SelectedIndex}, {StatusBox.SelectedValue ?? "null"}");
            StatusBox.SelectedValue = "paid";
            Console.WriteLine($"Status after: {StatusBox.SelectedIndex}, {StatusBox.SelectedValue}");
            Quantity.Value = 25;
            Console.WriteLine($"Quantity: {Quantity.Value}");
            Console.WriteLine($"Ship date: {ShipDate.SelectedDate?.ToString() ?? "null"}");
            Comment.Text = "leave at the door";
            Console.WriteLine($"Comment from code: {Comment.Text}");
        };
    }
}
```

```text
Gift: False, mixed: null
Courier: False, Pickup: True
Status before: -1, null
Status after: 1, paid
Quantity: 10
Ship date: null
Comment from code: leave at the door
```

- `IsChecked` имеет тип `bool?`: у флажка с `IsThreeState` есть третье состояние `null` («частично»).
- `RadioButton` с одним `GroupName` исключают друг друга: выбор «Pickup» снял «Courier».
- Без выбора `SelectedIndex` равен −1. `SelectedValuePath="Tag"` указывает, какое свойство элемента считать значением: пользователь видит «Paid order», программа получает `paid`.
- `Slider` не даёт выйти за `Maximum`: присвоено 25, получилось 10.
- `MaxLength` и `CharacterCasing` действуют **только на ввод пользователя**: из кода записана вся строка в нижнем регистре. Ограничения данных проверяют отдельно ([модуль 12](../12-validation/basics.ru.md)).
- Знак `_` в `Content="_Gift wrap"` задаёт клавишу доступа: <kbd>Alt</kbd>+<kbd>G</kbd> переключает флажок.

## Когда использовать

| Задача | Элемент | Вместо него |
|---|---|---|
| да/нет | `CheckBox` | — |
| один из 2–5 вариантов | `RadioButton` | `ComboBox` скрывает варианты |
| один из многих | `ComboBox` | `ListBox`, если нужно видеть список |
| таблица записей | `DataGrid` | `ListView` с `GridView` только для чтения |
| число в диапазоне | `Slider` | `TextBox` с проверкой для точного значения |
| только показать текст | `TextBlock` | `Label` — если нужна клавиша доступа к полю |

Поля числового ввода и автодополнения в стандартном наборе нет: их делают из `TextBox` или берут из сторонних библиотек. В WinForms те же элементы не умеют принимать произвольное содержимое.

## Попробуйте сами

<details><summary>Добавить в <code>Order</code> переопределение <code>ToString</code>, возвращающее <code>Number</code>. Что покажет кнопка?</summary>

`ORD-1001`: объект, не являющийся элементом, показывается результатом `ToString()`.

</details>

<details><summary>Убрать <code>GroupName</code> и разнести радиокнопки по разным панелям. Что изменится?</summary>

Они перестанут исключать друг друга: без `GroupName` группой считаются кнопки с общим родителем.

</details>

## Ошибки новичка

- ❌ Искать у кнопки свойство `Text` → ✅ `Content`.
- ❌ Писать `if (CheckBox.IsChecked)` → ✅ `IsChecked == true`: тип `bool?`.
- ❌ Надеяться на `MaxLength` как на проверку данных → ✅ проверять значение в коде.

## Итоги

- `ContentControl` держит один объект любого типа, `ItemsControl` — набор.
- Объект, не являющийся элементом, без шаблона показывается через `ToString()`.
- Выбор читают через `IsChecked`, `SelectedItem`, `SelectedValue`, `Value`, `Text`.
- Ограничения поля ввода не защищают значение, записанное из кода.

**Дальше:** переписывать значения между элементами и объектами вручную утомительно и хрупко. Это делает за разработчика [05 · Привязка данных](../05-data-binding/basics.ru.md).

## Связанные материалы

- [Windows Forms: элементы и события](../../../winforms/modules/02-controls-and-events/basics.ru.md)
- [Blazor: формы](../../../blazor/overview.ru.md)
- [UI в Unity](../../../unity/modules/06-ui/basics.ru.md)

## Источники

- [WPF content model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/wpf-content-model)
- [Controls](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/)
- [TextBox.MaxLength](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.textbox.maxlength)
