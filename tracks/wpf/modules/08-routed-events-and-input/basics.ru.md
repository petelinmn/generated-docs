---
title: "События и ввод: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 08-routed-events-and-input
part: 2
tags: [wpf, routed-event, input, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# События и ввод: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [07 · Свойства зависимости](../07-dependency-properties/basics.ru.md), [события в C#](../../../csharp/modules/09-delegates-events-lambdas/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Щелчок по номеру заказа в карточке — это щелчок по тексту, по панели, по рамке и по окну одновременно. Кто должен его обработать? Обычное событие C# знает только отправителя, а в WPF событие **проходит по дереву элементов**. Модуль объясняет этот маршрут и показывает, как одним обработчиком обслужить все кнопки панели.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## Три стратегии

**Маршрутизируемое событие** (routed event) доставляется не только элементу, на котором произошло, но и его предкам. Представьте обращение в организации: сначала приказ спускается сверху вниз, и каждый начальник может его перехватить; затем ответ поднимается снизу вверх.

```mermaid
flowchart LR
    W[Window] -->|Preview| B[Border] -->|Preview| P[StackPanel] -->|Preview| T[TextBlock]
    T -.->|MouseDown| P -.->|MouseDown| B -.->|MouseDown| W
```

| Стратегия | Направление | Пример |
|---|---|---|
| туннелирование (tunnel) | от корня к источнику, имя `Preview…` | `PreviewMouseDown` |
| всплытие (bubble) | от источника к корню | `MouseDown`, `Click` |
| прямое (direct) | только сам элемент | `MouseEnter` |

Свойство `Handled` в аргументах говорит «событие обработано»: обычные обработчики дальше по маршруту не вызываются.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Border x:Name="Card" Padding="10">
        <StackPanel x:Name="Panel">
            <TextBlock x:Name="Number" Text="ORD-1001" />
        </StackPanel>
    </Border>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Input;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private bool _handleInPanel;

    public MainWindow()
    {
        InitializeComponent();

        foreach (FrameworkElement element in new FrameworkElement[] { this, Card, Panel, Number })
        {
            string name = element == this ? "Window" : element.Name;
            element.PreviewMouseDown += (_, _) => Console.WriteLine($"  Preview {name}");
            element.MouseDown += (_, e) =>
            {
                Console.WriteLine($"  MouseDown {name}");
                if (_handleInPanel && element == Panel)
                {
                    e.Handled = true;
                }
            };
        }

        Card.AddHandler(MouseDownEvent, new MouseButtonEventHandler(
            (_, e) => Console.WriteLine($"  Card sees it anyway, handled = {e.Handled}")), handledEventsToo: true);

        Loaded += (_, _) =>
        {
            Click("normal click");
            _handleInPanel = true;
            Click("panel sets Handled");
        };
    }

    private void Click(string title)
    {
        Console.WriteLine(title);
        var args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = PreviewMouseDownEvent };
        Number.RaiseEvent(args);
        args.RoutedEvent = MouseDownEvent;
        Number.RaiseEvent(args);
    }
}
```

```text
normal click
  Preview Window
  Preview Card
  Preview Panel
  Preview Number
  MouseDown Number
  MouseDown Panel
  MouseDown Card
  Card sees it anyway, handled = False
  MouseDown Window
panel sets Handled
  Preview Window
  Preview Card
  Preview Panel
  Preview Number
  MouseDown Number
  MouseDown Panel
  Card sees it anyway, handled = True
```

- Сначала все `Preview` сверху вниз, потом `MouseDown` снизу вверх.
- Обработчик, добавленный с `handledEventsToo: true`, вызывается даже после `Handled`.
- Когда панель установила `Handled`, окно события не увидело.

Программа здесь поднимает события сама (`RaiseEvent`), чтобы порядок был виден без мыши. При настоящем щелчке маршрут тот же.

## Один обработчик на все кнопки

Всплытие позволяет подписаться на родителе. Записывается это присоединённым синтаксисом `Button.Click`.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel x:Name="Toolbar" Button.Click="OnToolbarClick">
        <Button x:Name="PayButton" Content="Pay" Tag="pay" />
        <Button x:Name="ShipButton" Content="Ship" Tag="ship" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        PayButton.MouseLeftButtonDown += (_, _) => Console.WriteLine("MouseLeftButtonDown (never printed)");
        PayButton.PreviewMouseLeftButtonDown += (_, _) => Console.WriteLine("PreviewMouseLeftButtonDown");

        Loaded += (_, _) =>
        {
            var args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = PreviewMouseLeftButtonDownEvent };
            PayButton.RaiseEvent(args);
            args.RoutedEvent = MouseLeftButtonDownEvent;
            PayButton.RaiseEvent(args);
            Console.WriteLine($"Handled by the button: {args.Handled}");

            PayButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            ShipButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        };
    }

    private void OnToolbarClick(object sender, RoutedEventArgs e)
    {
        var button = (Button)e.OriginalSource;
        Console.WriteLine($"Toolbar: sender = {sender.GetType().Name}, source = {button.Name}, action = {button.Tag}");
    }
}
```

```text
PreviewMouseLeftButtonDown
Handled by the button: True
Toolbar: sender = StackPanel, source = PayButton, action = pay
Toolbar: sender = StackPanel, source = ShipButton, action = ship
```

- `sender` — элемент, **на котором висит обработчик**, `OriginalSource` и `Source` — откуда событие пришло.
- `MouseLeftButtonDown` на кнопке не напечатано: кнопка сама помечает его обработанным и превращает в `Click`. Поэтому перехватывают `PreviewMouseLeftButtonDown`.

## Когда использовать

| Задача | Решение |
|---|---|
| действие по кнопке | [команда](../06-mvvm-and-commands/basics.ru.md) |
| одинаковые кнопки в списке | команда с `CommandParameter` или обработчик на родителе |
| запретить ввод до того, как его получит поле | туннелирующее событие и `Handled` |
| реакция на изменение значения | привязка, а не событие `TextChanged` |

В браузере [те же фазы](../../../javascript/overview.ru.md) capture и bubble, а `Handled` похож на `stopPropagation`.

## Попробуйте сами

<details><summary>Установить <code>Handled</code> в <code>PreviewMouseDown</code> окна. Что напечатается?</summary>

Ни один обычный обработчик дальше не вызовется, включая остальные `Preview`: программа поднимает `MouseDown` тем же объектом аргументов с `Handled = true`, и увидит его только подписка с `handledEventsToo`.

</details>

<details><summary>Чем <code>sender</code> отличается от <code>e.Source</code> в обработчике панели инструментов?</summary>

`sender` всегда панель, `Source` — нажатая кнопка.

</details>

## Ошибки новичка

- ❌ Приводить `sender` к `Button` в обработчике на панели → ✅ `e.Source`.
- ❌ Ждать `MouseLeftButtonDown` от кнопки → ✅ `Click` или `Preview`.
- ❌ Ставить `Handled = true` в каждом обработчике → ✅ только когда дальше событие действительно не нужно.

## Итоги

- `Preview` идёт вниз, основное событие — вверх.
- `Handled` останавливает обычные обработчики.
- Обработчик на родителе обслуживает всех потомков.
- Элементы управления могут поглощать события ввода.

**Дальше:** как задать вид элементов сразу для всего приложения — [09 · Ресурсы, стили, триггеры](../09-resources-styles-triggers/basics.ru.md).

## Связанные материалы

- [06 · MVVM и команды](../06-mvvm-and-commands/basics.ru.md)

## Источники

- [Routed events overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/events/routed-events-overview)
- [Input overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/input-overview)
