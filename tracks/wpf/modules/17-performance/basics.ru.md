---
title: "Производительность: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 17-performance
part: 3
tags: [wpf, performance, memory-leak, virtualization, freezable]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · Привязка данных](../05-data-binding/basics.ru.md), [13 · Потоки и async](../13-threading-and-async/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

**OrderDesk** открыт у оператора весь день. К вечеру он занимает гигабайт и отвечает с задержкой. Причин обычно три: работа в UI-потоке, лишние элементы и объекты, которые не освобождаются.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## Откуда утечки

Сборщик мусора освобождает объект, когда на него не осталось ссылок от «корней». **Утечка** в .NET — это забытая ссылка: долгоживущий объект держит короткоживущий. Как записка с вашим телефоном у всех подписчиков рассылки: пока не отписались, вас помнят.

```mermaid
flowchart LR
    R["static object"] -->|event handler| V["view"] --> T["its whole visual tree"]
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <TextBlock Text="leaks" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;

namespace OrderDesk;

public class Prices
{
    public static Prices Current { get; } = new();

    public event EventHandler? Changed;

    public void Raise() => Changed?.Invoke(this, EventArgs.Empty);
}

public class PlainOrder
{
    public string Customer { get; set; } = "Anna";
}

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += async (_, _) =>
        {
            var probes = new (string Name, WeakReference Ref)[]
            {
                ("static event", StrongEvent()),
                ("weak event", WeakEvent()),
                ("AddValueChanged", Descriptor(remove: false)),
                ("...and removed", Descriptor(remove: true)),
                ("binding, no INPC", Bound(BindingMode.OneWay)),
                ("same, OneTime", Bound(BindingMode.OneTime)),
            };

            await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            foreach (var (name, reference) in probes)
                Console.WriteLine($"{name,-18} {(reference.IsAlive ? "still alive" : "collected")}");
        };
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference StrongEvent()
    {
        var box = new TextBox();
        Prices.Current.Changed += (_, _) => box.Text = "new price";
        return new WeakReference(box);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference WeakEvent()
    {
        var view = new PriceView();
        WeakEventManager<Prices, EventArgs>.AddHandler(Prices.Current, nameof(Prices.Changed), view.OnChanged);
        return new WeakReference(view);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference Descriptor(bool remove)
    {
        var box = new TextBox();
        var property = DependencyPropertyDescriptor.FromProperty(TextBox.TextProperty, typeof(TextBox));
        EventHandler handler = (_, _) => { };
        property.AddValueChanged(box, handler);
        if (remove) property.RemoveValueChanged(box, handler);
        return new WeakReference(box);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference Bound(BindingMode mode)
    {
        var order = new PlainOrder();
        var text = new TextBlock();
        text.SetBinding(TextBlock.TextProperty,
            new Binding(nameof(PlainOrder.Customer)) { Source = order, Mode = mode });
        return new WeakReference(order);
    }
}

public class PriceView
{
    public void OnChanged(object? sender, EventArgs e) { }
}
```

```text
static event       still alive
weak event         collected
AddValueChanged    still alive
...and removed     collected
binding, no INPC   still alive
same, OneTime      collected
```

- Лямбда, подписанная на долгоживущее событие, захватила `box` и держит его.
- `WeakEventManager` хранит слабую ссылку на подписчика.
- `DependencyPropertyDescriptor` позволяет подписаться на изменение [свойства зависимости](../07-dependency-properties/basics.ru.md) снаружи элемента; после `AddValueChanged` объект удерживается, пока не вызван `RemoveValueChanged`.
- Привязка к свойству объекта **без** `INotifyPropertyChanged` и не свойству зависимости заставляет WPF подписываться через `PropertyDescriptor` (описание свойства из `System.ComponentModel`), и объект-источник удерживается. `OneTime` или реализация `INotifyPropertyChanged` это устраняют.

## Отзывчивость

Всё, что дольше кадра (около 16 мс), заметно. Долгое — в [фон](../13-threading-and-async/basics.ru.md), длинные списки — с [виртуализацией](../11-items-and-collections/advanced.ru.md), изображения — загружать в нужном размере (`BitmapImage.DecodePixelWidth`).

## Когда использовать

Оптимизируют после измерения, а не заранее: сначала находят, что медленно. Бесплатные привычки — отписки, виртуализация, `INotifyPropertyChanged` — соблюдают всегда.

| Симптом | Искать |
|---|---|
| окно замирает | работа в UI-потоке |
| память растёт при открытии окон | подписки и таймеры |
| тормозит прокрутка | виртуализация, тяжёлый шаблон строки |

## Попробуйте сами

<details><summary>Добавить <code>INotifyPropertyChanged</code> в <code>PlainOrder</code>. Что станет со строкой <code>binding</code>?</summary>

`collected`: WPF использует слабую подписку на `PropertyChanged`.

</details>

<details><summary>Чем опасен незаостановленный <code>DispatcherTimer</code> в окне?</summary>

Диспетчер держит таймер, таймер — обработчик, обработчик — окно.

</details>

## Ошибки новичка

- ❌ Подписаться и не отписаться → ✅ отписка в `Unloaded`/`Closed` или слабое событие.
- ❌ Оптимизировать наугад → ✅ профилировщик.
- ❌ `GC.Collect()` как лечение → ✅ найти ссылку.

## Итоги

- Утечка — забытая ссылка из долгоживущего объекта.
- События, дескрипторы, таймеры и привязки без уведомлений — главные источники.
- Отзывчивость — это свободный UI-поток.

**Дальше:** как проверить всё это автоматически — [18 · Тестирование](../18-testing/basics.ru.md).

## Связанные материалы

- [11 · Списки и коллекции](../11-items-and-collections/advanced.ru.md)

## Источники

- [Weak event patterns](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/events/weak-event-patterns)
- [Optimizing data binding](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/optimizing-performance-data-binding)
