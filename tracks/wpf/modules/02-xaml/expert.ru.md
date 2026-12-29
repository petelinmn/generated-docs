---
title: "XAML: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 02-xaml
part: 1
tags: [wpf, xaml, markup-extension, type-converter, attached-property]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# XAML: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как разметка попадает в приложение

```mermaid
flowchart LR
    X["MainWindow.xaml"] -->|markup compiler| B["MainWindow.baml"]
    X -->|markup compiler| G["MainWindow.g.cs"]
    B --> A["assembly resources"]
    G --> A
    A -->|InitializeComponent| O["object tree"]
```

Компилятор разметки создаёт в `obj/` два файла. `MainWindow.g.cs` объявляет `partial`-часть класса: поля для `x:Name`, метод `InitializeComponent` и `Connect`, который по номеру присваивает поля и подписывает обработчики. `MainWindow.baml` — двоичная форма разметки: при запуске разбирать XML не нужно. Значения атрибутов по-прежнему преобразуются конвертерами при загрузке, поэтому `Width="wide"` проходит сборку.

## Справочник по языку XAML

| Конструкция | Назначение |
|---|---|
| `x:Class` | класс code-behind для корневого элемента |
| `x:Name` | имя объекта и поле класса |
| `x:Key` | ключ в словаре |
| `x:Shared` | `False` — новый экземпляр на каждое обращение |
| `x:Type` | объект `Type` |
| `x:Static` | статическое поле, свойство, константа, значение перечисления |
| `x:Null` | `null` |
| `x:Array` | массив заданного типа |
| `x:TypeArguments` | аргументы обобщённого корневого типа |
| `x:FieldModifier` | доступность сгенерированного поля (по умолчанию `internal`) |
| `x:Code` | код C# внутри разметки; лучше не использовать |
| `xml:space="preserve"` | сохранить пробелы в тексте |
| `mc:Ignorable` | пространства имён, пропускаемые загрузчиком (данные дизайнера `d:`) |

Синтаксис значений: `{Ext Positional, Name=Value}`; кавычки внутри расширения — одинарные; `{}` экранирует строку, начинающуюся с фигурной скобки; вложенные расширения допустимы: `{Binding Converter={StaticResource C}}`.

Коллекции: если свойство — коллекция, вложенные элементы добавляются в неё; если словарь — каждому нужен `x:Key` (или неявный ключ, например `TargetType` стиля).

Требования к типу в разметке: открытый, не абстрактный, с открытым конструктором без параметров; свойства — с открытым сеттером (кроме коллекций).

## Подвохи

1. **Событие во время загрузки.** `Minimum`, `IsChecked`, `Text` могут вызвать обработчик раньше, чем созданы следующие элементы ([разбор](advanced.ru.md#события-во-время-загрузки-разметки)).

2. **Ссылка вперёд на ресурс** в `StaticResource` — исключение при запуске.

3. **Общий экземпляр.** Элемент управления, объявленный ресурсом и использованный дважды, не может иметь двух родителей; нужен `x:Shared="False"` или шаблон.

4. **Культура в разметке.** Значения атрибутов разбираются по инвариантным правилам (точка — десятичный разделитель), а `StringFormat` привязки использует `Language` элемента, по умолчанию `en-US`.

5. **`Initialized` уже прошло** к моменту подписки после `InitializeComponent`; переопределите `OnInitialized` или подпишитесь в разметке.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| расширение разметки | короткая разметка, переиспользуемая логика | скрытое поведение, хуже дизайнер |
| конвертер типов | тип задаётся строкой везде | ошибки строки видны только при запуске |
| разметка из строки | интерфейс меняется без сборки | нет проверки, риск выполнения кода |

## Code review

Изменение из PR: ползунок скидки с подписью. Разметка на ревью:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="400" Height="300">
    <StackPanel>
        <Slider x:Name="DiscountSlider" Minimum="5" Maximum="50" ValueChanged="OnDiscountChanged" />
        <TextBlock x:Name="DiscountText" Foreground="#FF4682B4" />
        <TextBlock x:Name="HintText" Foreground="#FF4682B4" Text="Discount in percent" />
    </StackPanel>
</Window>
```

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Console.WriteLine("Window loaded");
    }

    private void OnDiscountChanged(object sender, RoutedPropertyChangedEventArgs<double> e) =>
        DiscountText.Text = $"{e.NewValue:F0}%";
}
```

| Где | Важность | Замечание |
|---|---|---|
| `ValueChanged` + `Minimum="5"` | блокирующая | обработчик вызывается во время загрузки, `DiscountText` ещё `null`: окно не открывается |
| `Foreground="#FF4682B4"` ×2 | низкая | цвет продублирован; вынести в ресурс |
| обработчик | низкая | формат зависит от культуры Windows |

Исправленный код (подпись объявлена выше ползунка, начальное значение задаётся явно):

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="400" Height="300">
    <Window.Resources>
        <SolidColorBrush x:Key="AccentBrush" Color="SteelBlue" />
    </Window.Resources>
    <StackPanel>
        <TextBlock x:Name="DiscountText" Foreground="{StaticResource AccentBrush}" />
        <TextBlock Foreground="{StaticResource AccentBrush}" Text="Discount in percent" />
        <Slider x:Name="DiscountSlider" Minimum="5" Maximum="50" ValueChanged="OnDiscountChanged" />
    </StackPanel>
</Window>
```

```csharp
using System.Globalization;
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ShowDiscount(DiscountSlider.Value);
        Console.WriteLine($"Window loaded, discount = {DiscountText.Text}");
    }

    private void OnDiscountChanged(object sender, RoutedPropertyChangedEventArgs<double> e) =>
        ShowDiscount(e.NewValue);

    private void ShowDiscount(double percent) =>
        DiscountText.Text = string.Format(CultureInfo.InvariantCulture, "{0:F0}%", percent);
}
```

```text
Window loaded, discount = 5%
```

## Чек-лист code review

- Обработчики, срабатывающие при загрузке, не обращаются к ещё не созданным элементам.
- Повторяющиеся цвета, отступы и строки вынесены в ресурсы.
- `x:Name` есть только там, где нужен.
- `DynamicResource` используется осознанно.
- Нет загрузки XAML из недоверенных источников.
- Изменённое окно открывалось хотя бы раз: сборка не проверяет значения.

## Вопросы с собеседований

**1. Что такое XAML?**

<details><summary>Ответ</summary>

XML-запись создания и настройки объектов .NET.

</details>

**2. Что такое BAML?**

<details><summary>Ответ</summary>

Двоичная форма XAML, встроенная в сборку и читаемая при `InitializeComponent`.

</details>

**3. Чем `x:Name` отличается от `Name`?**

<details><summary>Ответ</summary>

`Name` — свойство `FrameworkElement`; `x:Name` — директива языка, работает и для объектов без такого свойства. Оба регистрируют имя и создают поле.

</details>

**4. StaticResource и DynamicResource: разница?**

<details><summary>Ответ</summary>

Однократный поиск при загрузке против отслеживаемой ссылки по ключу; вторая дороже, но видит изменения и ссылки вперёд.

</details>

**5. Что такое присоединённое свойство?**

<details><summary>Ответ</summary>

Свойство, объявленное одним типом и задаваемое на другом объекте, реализуется методами `GetX` и `SetX`.

</details>

**6. Подвох: проверяет ли сборка значения атрибутов?**

<details><summary>Ответ</summary>

Не все: несуществующее свойство — ошибка сборки, а `Width="wide"` — исключение при запуске.

</details>

**7. Как написать своё расширение разметки?**

<details><summary>Ответ</summary>

Унаследовать `MarkupExtension` и переопределить `ProvideValue`.

</details>

**8. Логическое и визуальное дерево?**

<details><summary>Ответ</summary>

Первое повторяет разметку и содержимое; второе включает элементы из шаблонов, по нему идёт отрисовка и попадание мыши.

</details>

**9. Можно ли обойтись без XAML?**

<details><summary>Ответ</summary>

Да, всё создаётся кодом; шаблоны кодом писать значительно сложнее.

</details>

**10. Подвох: почему `TextBlock` с переносами строк показывает одну строку?**

<details><summary>Ответ</summary>

Пробельные символы в XAML схлопываются в один пробел; нужен `xml:space="preserve"` или `<LineBreak/>`.

</details>

## Шпаргалка

```text
element = object, attribute = property/event, nested = content
{StaticResource K} {DynamicResource K} {x:Static ns:Type.Member} {x:Null} {Binding Path}
build error: unknown property / run-time error: bad value, forward StaticResource
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)
- [03 · Компоновка: экспертная](../03-layout/expert.ru.md)

## Источники

- [x: Language Namespace features](https://learn.microsoft.com/en-us/dotnet/desktop/xaml-services/namespace-language-features)
- [XAML security considerations](https://learn.microsoft.com/en-us/dotnet/desktop/xaml-services/security-considerations)
- [XAML and custom classes for WPF](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/xaml-and-custom-classes-for-wpf)
