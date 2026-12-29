---
title: "Свои элементы управления: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 15-custom-controls
part: 3
tags: [wpf, custom-control, user-control, generic-xaml, automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Свои элементы управления: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [07 · Свойства зависимости](../07-dependency-properties/basics.ru.md), [10 · Шаблоны](../10-templates/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Сумма заказа с подписью повторяется в трёх окнах **OrderDesk**, а количество товара хочется вводить кнопками «−» и «+». Стиль и шаблон тут не помогут: нужен новый элемент со своими свойствами.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка). `UserControl` создаётся командой `dotnet new wpf-usercontrol -n PriceTag`.

## Два пути

| | `UserControl` | Custom control |
|---|---|---|
| из чего состоит | XAML + code-behind, как окно | класс + шаблон по умолчанию в `Themes/Generic.xaml` |
| чужой шаблон | заменить нельзя осмысленно | можно целиком |
| когда | собрать готовые элементы для своего приложения | переиспользуемый элемент, библиотека |

```mermaid
flowchart LR
    UC["UserControl"] --> X["its own XAML<br>fixed structure"]
    CC["Custom control"] --> K["behavior in C#"] --> T["ControlTemplate<br>replaceable"]
```

## UserControl

`PriceTag.xaml`:

```xml
<UserControl x:Class="OrderDesk.PriceTag"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <StackPanel x:Name="Root" Orientation="Horizontal">
        <TextBlock Text="Total: " />
        <TextBlock x:Name="Text" Text="{Binding Amount, StringFormat=N2}" />
    </StackPanel>
</UserControl>
```

`PriceTag.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public partial class PriceTag : UserControl
{
    public static readonly DependencyProperty AmountProperty = DependencyProperty.Register(
        nameof(Amount), typeof(decimal), typeof(PriceTag));

    public PriceTag()
    {
        InitializeComponent();
        // Bindings inside look at this control, while the outside DataContext stays untouched
        Root.DataContext = this;
    }

    public decimal Amount
    {
        get => (decimal)GetValue(AmountProperty);
        set => SetValue(AmountProperty, value);
    }

    public string DisplayedText => Text.Text;
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <local:PriceTag x:Name="Price" Amount="1200" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Automation.Peers;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = "window data";
        ContentRendered += (_, _) =>
        {
            Console.WriteLine($"shows: {Price.DisplayedText}");
            Console.WriteLine($"control DataContext: {Price.DataContext}");
            var peer = UIElementAutomationPeer.CreatePeerForElement(Price);
            Console.WriteLine($"automation: {peer.GetType().Name}, {peer.GetAutomationControlType()}");
        };
    }
}
```

```text
shows: 1,200.00
control DataContext: window data
automation: UserControlAutomationPeer, Custom
```

- `Amount` — [свойство зависимости](../07-dependency-properties/basics.ru.md), поэтому его можно задать атрибутом и привязать снаружи.
- Контекст данных назначен **внутреннему** корню `Root`, а не самому элементу. Если написать `DataContext = this`, внешняя привязка `Amount="{Binding Total}"` стала бы искать `Total` в `PriceTag`.
- Контекст самого элемента по-прежнему унаследован от окна.

## Когда использовать

| Задача | Средство |
|---|---|
| другой вид готового элемента | [стиль или шаблон](../10-templates/basics.ru.md) |
| добавить поведение к элементу | attached property или behavior (класс, добавляющий поведение готовому элементу без наследования) |
| собрать блок из элементов | `UserControl` |
| новое поведение с заменяемым видом | custom control |

Сначала проверяют, не хватит ли шаблона: свой класс — это код, который придётся поддерживать.

## Попробуйте сами

<details><summary>Заменить <code>Root.DataContext = this</code> на <code>DataContext = this</code> и задать <code>Amount="{Binding}"</code> при <code>DataContext = 5m</code> у окна. Что покажет элемент?</summary>

Не 5: `{Binding}` теперь ссылается на сам `PriceTag`, и преобразовать его в `decimal` нельзя.

</details>

<details><summary>Зачем свойство зависимости, а не обычное?</summary>

Обычное нельзя сделать целью привязки и анимировать, и оно не уведомляет об изменении.

</details>

## Ошибки новичка

- ❌ `DataContext = this` в `UserControl` → ✅ контекст внутреннему корню или `ElementName`.
- ❌ Обычное свойство вместо свойства зависимости → ✅ `DependencyProperty.Register`.
- ❌ Свой элемент там, где хватает шаблона → ✅ шаблон.

## Итоги

- `UserControl` — композиция, custom control — новое поведение с заменяемым видом.
- Внешние свойства — свойства зависимости.
- Контекст данных самого элемента не трогают.

**Дальше:** нарисовать график продаж и оживить интерфейс — [16 · Графика и анимация](../16-graphics-and-animation/basics.ru.md).

## Связанные материалы

- [Windows Forms: свои элементы управления](../../../winforms/modules/11-custom-controls/basics.ru.md)
- [07 · Свойства зависимости](../07-dependency-properties/advanced.ru.md)

## Источники

- [Control authoring overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/control-authoring-overview)
- [UserControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.usercontrol)
