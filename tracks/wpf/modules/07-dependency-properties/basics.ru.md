---
title: "Свойства зависимости: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 07-dependency-properties
part: 2
tags: [wpf, dependency-property, attached-property, value-precedence]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Свойства зависимости: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · Привязка данных](../05-data-binding/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Свойство `Width` кнопки может прийти из разметки, из стиля, из триггера при наведении мыши или из анимации — и при этом уведомляет о своих изменениях и может быть целью привязки. Обычное свойство C# с полем так не умеет. За этим стоят **свойства зависимости** (dependency properties). Модуль объясняет, как они устроены, и показывает, как добавить своё — например, оценку заказа для **OrderDesk**.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## Идея

Обычное свойство хранит значение в поле объекта. У свойства зависимости поля нет: значение берётся из общей системы, которая знает все его источники и выбирает главный. Аналогия — температура в здании с несколькими регуляторами: общий режим, настройка этажа, ручной пульт в комнате. Действует самый «сильный», а если пульт выключить, возвращается настройка этажа.

```mermaid
flowchart TD
    A["local value"] --> E["effective value"]
    B["style and triggers"] --> E
    C["inherited from parent"] --> E
    D["default from metadata"] --> E
    E --> F["coercion"] --> G["GetValue"]
```

Побочная выгода — память: тысяча кнопок не хранит тысячу копий неизменённых значений.

## Своё свойство

Свойство регистрируют один раз в статическом поле, а обычное свойство .NET служит удобной обёрткой над `GetValue` и `SetValue`. Класс должен наследоваться от `DependencyObject` (все элементы WPF наследуются).

| Часть регистрации | Назначение |
|---|---|
| имя, тип, тип-владелец | идентификация |
| значение по умолчанию | когда никто значение не задал |
| обратный вызов изменения | реакция на новое значение |
| приведение (coerce) | подправить значение, например ограничить диапазон |
| проверка (validate) | отвергнуть недопустимое значение исключением |

`RatingControl.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public class RatingControl : TextBlock
{
    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(int), typeof(RatingControl),
        new FrameworkPropertyMetadata(5, OnMaximumChanged));

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(int), typeof(RatingControl),
        new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged, CoerceValueRange),
        value => (int)value >= 0);

    public int Maximum
    {
        get => (int)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public int Value
    {
        get => (int)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    private static object CoerceValueRange(DependencyObject d, object baseValue) =>
        Math.Min((int)baseValue, ((RatingControl)d).Maximum);

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        Console.WriteLine($"Value changed: {e.OldValue} -> {e.NewValue}");
        ((RatingControl)d).Text = new string('*', (int)e.NewValue);
    }

    private static void OnMaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        d.CoerceValue(ValueProperty);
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
        <local:RatingControl x:Name="Rating" />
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
            Console.WriteLine($"Default: {Rating.Value}");
            Rating.Value = 4;
            Rating.Value = 9;
            Console.WriteLine($"Asked for 9, got {Rating.Value}");
            Rating.Maximum = 10;
            Console.WriteLine($"Maximum raised: {Rating.Value}");
            try
            {
                Rating.Value = -1;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"-1 rejected: {ex.GetType().Name}");
            }
        };
    }
}
```

```text
Default: 0
Value changed: 0 -> 4
Value changed: 4 -> 5
Asked for 9, got 5
Value changed: 5 -> 9
Maximum raised: 9
-1 rejected: ArgumentException
```

- `0 -> 4` и `4 -> 5`: попытка записать 9 приведена к `Maximum`, равному 5.
- Когда `Maximum` поднят до 10, значение само стало 9. Система **помнит запрошенное значение** и применяет приведение поверх него: `OnMaximumChanged` просит пересчитать (`CoerceValue`).
- `-1` не прошло проверку: `ArgumentException`.
- `BindsTwoWayByDefault` делает привязку к `Value` двусторонней без `Mode`.

Реакцию на изменение пишут в обратном вызове, а не в сеттере обёртки: разметка, стили и привязки вызывают `SetValue` напрямую, минуя сеттер.

## Когда использовать

Своё свойство зависимости нужно, когда оно должно задаваться стилем, анимироваться, быть целью привязки или наследоваться — то есть у **своих элементов управления** ([модуль 15](../15-custom-controls/basics.ru.md)). Модели представления используют обычные свойства с `INotifyPropertyChanged`.

| | Свойство зависимости | `INotifyPropertyChanged` |
|---|---|---|
| где | элементы интерфейса | объекты данных |
| цель привязки | да | нет |
| стили и анимация | да | нет |
| доступ из любого потока | нет | как у обычного объекта |

## Попробуйте сами

<details><summary>Убрать <code>OnMaximumChanged</code> из регистрации <code>Maximum</code>. Что напечатает «Maximum raised»?</summary>

`5`: приведение не пересчитывается, пока его не попросят.

</details>

<details><summary>Записать <code>Rating.Value = 4</code> дважды подряд. Сколько будет сообщений?</summary>

Одно: обратный вызов срабатывает только при изменении действующего значения.

</details>

## Ошибки новичка

- ❌ Логика в сеттере обёртки → ✅ в обратном вызове изменения.
- ❌ Имя поля не по правилу → ✅ `ValueProperty` для свойства `Value`: на это опираются инструменты.
- ❌ Свойство зависимости в модели представления → ✅ обычное свойство с уведомлением.

## Итоги

- Значение свойства зависимости вычисляется из нескольких источников.
- Регистрация задаёт значение по умолчанию и обратные вызовы.
- Приведение сохраняет запрошенное значение.
- Обёртка — только `GetValue` и `SetValue`.

**Дальше:** так же по дереву «путешествуют» и события — [08 · События и ввод](../08-routed-events-and-input/basics.ru.md).

## Связанные материалы

- [Свойства в C#](../../../csharp/modules/04-oop-basics/basics.ru.md)

## Источники

- [Dependency properties overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/properties/dependency-properties-overview)
- [Dependency property callbacks and validation](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/properties/dependency-property-callbacks-and-validation)
