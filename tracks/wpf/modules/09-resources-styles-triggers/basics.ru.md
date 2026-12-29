---
title: "Ресурсы, стили, триггеры: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 09-resources-styles-triggers
part: 2
tags: [wpf, style, trigger, resource-dictionary, theme]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Ресурсы, стили, триггеры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · XAML](../02-xaml/basics.ru.md), [07 · Свойства зависимости](../07-dependency-properties/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В окне заказа **OrderDesk** двадцать кнопок должны выглядеть одинаково, кнопка «Сохранить» — выделяться, а просроченный неоплаченный заказ — краснеть. Задавать это атрибутами на каждом элементе значит двадцать раз повторить одно и то же. **Стиль** описывает набор значений один раз, **триггер** меняет их по условию.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## Стиль

Стиль — это [ресурс](../02-xaml/basics.ru.md) с набором **сеттеров** (`Setter`: свойство и значение). `TargetType` называет тип элементов. Как стиль в текстовом редакторе: изменили «Заголовок 1» — изменились все заголовки.

| Объявление | Кому применяется |
|---|---|
| без `x:Key` (**неявный** стиль) | всем элементам **точно этого** типа в области видимости |
| с `x:Key` | только тем, кто сослался: `Style="{StaticResource Primary}"` |

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <Style TargetType="Button">
            <Setter Property="Margin" Value="4" />
            <Setter Property="MinWidth" Value="100" />
        </Style>
        <Style x:Key="Primary" TargetType="Button" BasedOn="{StaticResource {x:Type Button}}">
            <Setter Property="FontWeight" Value="Bold" />
        </Style>
        <Style x:Key="Lonely" TargetType="Button">
            <Setter Property="FontWeight" Value="Bold" />
        </Style>
    </Window.Resources>
    <StackPanel>
        <Button x:Name="Plain" Content="Cancel" />
        <Button x:Name="Save" Content="Save" Style="{StaticResource Primary}" />
        <Button x:Name="NoBase" Content="Delete" Style="{StaticResource Lonely}" />
        <ToggleButton x:Name="Toggle" Content="Pin" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls.Primitives;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            foreach (ButtonBase button in new ButtonBase[] { Plain, Save, NoBase, Toggle })
            {
                Console.WriteLine($"{button.Name,-7} MinWidth={button.MinWidth,-4} Margin={button.Margin.Left,-2} {button.FontWeight}");
            }
        };
    }
}
```

```text
Plain   MinWidth=100  Margin=4  Normal
Save    MinWidth=100  Margin=4  Bold
NoBase  MinWidth=0    Margin=0  Bold
Toggle  MinWidth=0    Margin=0  Normal
```

- `Plain` получил неявный стиль.
- `Save` получил `Primary`, унаследованный через `BasedOn` от неявного: и отступы, и жирный шрифт.
- `NoBase` — стиль без `BasedOn`: он **заменяет** неявный целиком, отступы пропали.
- `ToggleButton` не получил неявный стиль кнопки, хотя это тоже кнопка: совпадение типа должно быть точным.

## Триггеры

**Триггер** — сеттеры, действующие, пока выполняется условие. `Trigger` смотрит на свойство самого элемента (`IsMouseOver`), `DataTrigger` — на данные через привязку, `Multi…` требует нескольких условий сразу. Отменять ничего не нужно: условие пропало — значение вернулось.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <Style x:Key="Status" TargetType="TextBlock">
            <Setter Property="Foreground" Value="Black" />
            <Style.Triggers>
                <DataTrigger Binding="{Binding Paid}" Value="True">
                    <Setter Property="Foreground" Value="Green" />
                </DataTrigger>
                <MultiDataTrigger>
                    <MultiDataTrigger.Conditions>
                        <Condition Binding="{Binding Paid}" Value="False" />
                        <Condition Binding="{Binding Overdue}" Value="True" />
                    </MultiDataTrigger.Conditions>
                    <Setter Property="Foreground" Value="Red" />
                </MultiDataTrigger>
            </Style.Triggers>
        </Style>
    </Window.Resources>
    <StackPanel>
        <TextBlock x:Name="Status" Text="ORD-1001" Style="{StaticResource Status}" />
        <TextBlock x:Name="Fixed" Text="ORD-1001" Style="{StaticResource Status}" Foreground="Gray" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;

namespace OrderDesk;

public class OrderState : INotifyPropertyChanged
{
    private bool _paid;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool Overdue { get; init; }

    public bool Paid
    {
        get => _paid;
        set
        {
            _paid = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Paid)));
        }
    }
}

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var order = new OrderState { Overdue = true };
        DataContext = order;

        Loaded += (_, _) =>
        {
            Show("unpaid, overdue");
            order.Paid = true;
            Show("paid");
        };
    }

    private void Show(string title)
    {
        static string Name(Brush b) => new BrushConverter().ConvertToString(b)!;
        Console.WriteLine($"{title,-16} status={Name(Status.Foreground)}, with local value={Name(Fixed.Foreground)}");
    }
}
```

```text
unpaid, overdue  status=#FFFF0000, with local value=#FF808080
paid             status=#FF008000, with local value=#FF808080
```

Первый текст меняет цвет вслед за моделью. Второй остаётся серым: локальное значение `Foreground="Gray"` сильнее стиля ([приоритеты](../07-dependency-properties/advanced.ru.md)). Цвет, который должен меняться триггером, задают сеттером стиля, а не атрибутом.

## Когда использовать

| Инструмент | Для чего |
|---|---|
| атрибут | разовое значение |
| ресурс | одно значение в нескольких местах |
| стиль | набор значений для многих элементов |
| триггер | вид, зависящий от состояния |
| [шаблон](../10-templates/basics.ru.md) | другая структура элемента |

Стиль меняет только значения свойств. Скруглить углы кнопки или поставить значок внутрь всех кнопок стилем без шаблона нельзя.

## Попробуйте сами

<details><summary>Добавить <code>Width="70"</code> на кнопку <code>Save</code>. Подействует ли <code>MinWidth=100</code>?</summary>

Да: `MinWidth` из стиля остаётся и сильнее `Width` при компоновке, кнопка будет шириной 100.

</details>

<details><summary>Поменять местами два триггера, условия которых верны одновременно. Важен ли порядок?</summary>

Да: при конфликте действует объявленный позже.

</details>

## Ошибки новичка

- ❌ Свой стиль с ключом без `BasedOn` → ✅ `BasedOn="{StaticResource {x:Type Button}}"`.
- ❌ Локальный атрибут и триггер на то же свойство → ✅ значение по умолчанию в сеттере.
- ❌ Неявный стиль «для всех кнопок», рассчитывая на наследников → ✅ для каждого типа свой.

## Итоги

- Стиль — переиспользуемый набор сеттеров.
- Неявный стиль действует на точный тип; ключевой стиль без `BasedOn` его заменяет.
- Триггеры меняют значения по условию и сами их возвращают.
- Локальное значение сильнее стиля и триггера.

**Дальше:** как изменить не значения, а саму структуру элемента — [10 · Шаблоны](../10-templates/basics.ru.md).

## Связанные материалы

- [05 · Привязка данных](../05-data-binding/basics.ru.md)

## Источники

- [Styles and templates](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/styles-templates-overview)
- [Style.BasedOn](https://learn.microsoft.com/en-us/dotnet/api/system.windows.style.basedon)
