---
title: "События и ввод: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 08-routed-events-and-input
part: 2
tags: [wpf, routed-event, input, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# События и ввод: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Своё маршрутизируемое событие

Событие регистрируют, как и свойство зависимости, в статическом поле. **Классовый обработчик** (`RegisterClassHandler`) относится ко всем экземплярам типа и вызывается раньше обработчиков экземпляра — так элементы реализуют свою встроенную реакцию.

`OrderRow.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public class OrderRow : TextBlock
{
    public static readonly RoutedEvent ApprovedEvent = EventManager.RegisterRoutedEvent(
        "Approved", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(OrderRow));

    static OrderRow() =>
        EventManager.RegisterClassHandler(typeof(OrderRow), ApprovedEvent,
            new RoutedEventHandler((_, _) => Console.WriteLine("class handler")));

    public event RoutedEventHandler Approved
    {
        add => AddHandler(ApprovedEvent, value);
        remove => RemoveHandler(ApprovedEvent, value);
    }

    public void Approve() => RaiseEvent(new RoutedEventArgs(ApprovedEvent, this));
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel x:Name="List" local:OrderRow.Approved="OnApproved">
        <local:OrderRow x:Name="Row" Text="ORD-1001" />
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
        Row.Approved += (_, _) => Console.WriteLine("instance handler");
        Loaded += (_, _) => Row.Approve();
    }

    private void OnApproved(object sender, RoutedEventArgs e) =>
        Console.WriteLine($"parent handler: {((OrderRow)e.Source).Text}");
}
```

```text
class handler
instance handler
parent handler: ORD-1001
```

## Клавиатура, ввод текста и фокус

Нажатие клавиши даёт `KeyDown`, а набранный символ — отдельное событие `TextInput` с учётом раскладки. Фильтровать вводимые знаки удобнее по `PreviewTextInput`.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel>
        <TextBox x:Name="QuantityBox" PreviewTextInput="OnQuantityInput" />
        <TextBox x:Name="CommentBox" PreviewKeyDown="OnCommentKey" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Input;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            QuantityBox.Focus();
            Console.WriteLine($"Focused: {((FrameworkElement)Keyboard.FocusedElement).Name}");
            Type("4");
            Type("x");
            Type("2");
            Console.WriteLine($"Quantity box: {QuantityBox.Text}");

            QuantityBox.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
            Console.WriteLine($"After Tab: {((FrameworkElement)Keyboard.FocusedElement).Name}");

            var escape = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(this)!, 0, Key.Escape)
            {
                RoutedEvent = Keyboard.PreviewKeyDownEvent
            };
            CommentBox.Text = "draft";
            CommentBox.RaiseEvent(escape);
            Console.WriteLine($"Comment after Esc: \"{CommentBox.Text}\", handled = {escape.Handled}");
        };
    }

    private void Type(string text) =>
        TextCompositionManager.StartComposition(new TextComposition(InputManager.Current, QuantityBox, text));

    private void OnQuantityInput(object sender, TextCompositionEventArgs e) =>
        e.Handled = !e.Text.All(char.IsAsciiDigit);

    private void OnCommentKey(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            CommentBox.Clear();
            e.Handled = true;
        }
    }
}
```

```text
Focused: QuantityBox
Quantity box: 42
After Tab: CommentBox
Comment after Esc: "", handled = True
```

Фильтр ввода — удобство, а не проверка данных: вставка из буфера идёт командой `Paste` и присваивание из кода тоже минуют `PreviewTextInput`. Значение проверяют отдельно ([модуль 12](../12-validation/basics.ru.md)).

Различают **фокус клавиатуры** (один элемент на всё приложение) и **логический фокус** (запоминается в каждой области фокуса: меню, панель инструментов, окно). `Focus()` возвращает `false`, если элемент не может принять фокус.

## Лучшие практики

- Горячие клавиши задавать `KeyBinding`, а не разбором `KeyDown`.
- Начальный фокус ставить в `Loaded` или `FocusManager.FocusedElement`.
- Для перетаскивания захватывать мышь (`CaptureMouse`) и освобождать её; обрабатывать `LostMouseCapture`.

## Частые ошибки

- ❌ Фильтр в `PreviewTextInput` как единственная проверка → ✅ проверка значения в модели.
- ❌ `Focus()` в конструкторе окна → ✅ в `Loaded`.
- ❌ Забыть `ReleaseMouseCapture` → ✅ иначе остальной интерфейс не получает щелчки.

## Сравнение с другими треками

В [React](../../../react/overview.ru.md) события тоже всплывают по дереву компонентов; в [Unity UI Toolkit](../../../unity/modules/06-ui/basics.ru.md) есть фазы, похожие на туннелирование и всплытие.

## Связанные материалы

- [15 · Свои элементы управления](../15-custom-controls/advanced.ru.md)

## Источники

- [Marking routed events as handled](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/marking-routed-events-as-handled-and-class-handling)
- [Focus overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/focus-overview)
