---
title: "XAML: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 02-xaml
part: 1
tags: [wpf, xaml, markup-extension, type-converter, attached-property]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# XAML: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Первое приложение](../01-first-app/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В [первом модуле](../01-first-app/basics.ru.md) окно описывалось файлом `.xaml` без объяснения его правил. Здесь разбирается, как разметка превращается в объекты: элементы, атрибуты, вложенность, пространства имён и фигурные скобки. После модуля можно прочитать незнакомую разметку и сказать, какой код C# ей соответствует.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `App.xaml` с `StartupUri="MainWindow.xaml"`, `App.xaml.cs` — пустой класс. Каждый пример заменяет файлы `MainWindow`. Запуск — `dotnet run`.

## Разметка описывает объекты

XAML — это не отдельный язык интерфейса, а способ записать создание объектов .NET в виде XML. Аналогия — накладная: в ней перечислены предметы и их характеристики, а собирает по ней кто-то другой. Здесь сборщик — загрузчик XAML.

| XAML | C# |
|---|---|
| элемент `<Button />` | `new Button()` |
| атрибут `Width="80"` | `button.Width = 80` |
| атрибут `Click="OnPay"` | `button.Click += OnPay` |
| вложенный элемент | добавление в содержимое или коллекцию |
| `x:Name="PayButton"` | поле `PayButton` в классе окна |

```mermaid
flowchart TD
    W["Window"] --> S["StackPanel"]
    S --> T["TextBlock"]
    S --> B["Button"]
    B --> S2["StackPanel"]
    S2 --> C["CheckBox"]
    S2 --> T2["TextBlock"]
```

## Атрибуты, свойства-элементы и содержимое

Простое значение пишется атрибутом. Если значение само является объектом, используется **свойство-элемент** `<Button.Content>`. У большинства элементов есть **свойство содержимого** (content property): вложенное без указания свойства попадает в него (`Content` у кнопки, `Children` у панелей).

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="400" Height="250">
    <StackPanel x:Name="Root" Margin="16,8" Background="WhiteSmoke">
        <TextBlock FontSize="18" FontWeight="Bold">
            Order
            ORD-1001
        </TextBlock>
        <Button>
            <Button.Content>
                <StackPanel Orientation="Horizontal">
                    <CheckBox />
                    <TextBlock Text="Paid" />
                </StackPanel>
            </Button.Content>
        </Button>
    </StackPanel>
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

        Console.WriteLine($"Margin: {Root.Margin} ({Root.Margin.GetType().Name})");
        Console.WriteLine($"Background: {Root.Background} ({Root.Background.GetType().Name})");
        Dump(this, 0);
    }

    private static void Dump(object node, int depth)
    {
        string text = node is TextBlock t ? $" \"{t.Text}\"" : "";
        Console.WriteLine($"{new string(' ', depth * 2)}{node.GetType().Name}{text}");

        if (node is DependencyObject parent)
        {
            foreach (object child in LogicalTreeHelper.GetChildren(parent))
            {
                Dump(child, depth + 1);
            }
        }
    }
}
```

```text
Margin: 16,8,16,8 (Thickness)
Background: #FFF5F5F5 (SolidColorBrush)
MainWindow
  StackPanel
    TextBlock "Order ORD-1001"
      String
    Button
      StackPanel
        CheckBox
        TextBlock "Paid"
          String
```

Что произошло:

- Строки `"16,8"` и `"WhiteSmoke"` превратились в объекты `Thickness` и `SolidColorBrush`. Это делает **конвертер типов** (type converter): загрузчик видит тип свойства и вызывает преобразование строки. `"16,8"` значит 16 слева и справа, 8 сверху и снизу.
- Переносы строк внутри `TextBlock` схлопнулись в один пробел: получилось `Order ORD-1001`.
- Дерево повторяет вложенность разметки. Это **логическое дерево**: элементы и их содержимое.

## То же самое на C#

Всё, что пишется в разметке, можно написать кодом. `MainWindow.xaml` — пустое окно с `Title="Order desk" Width="400" Height="250"`:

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

        var title = new TextBlock { Text = "Order ORD-1001", FontSize = 18, FontWeight = FontWeights.Bold };

        var root = new StackPanel { Margin = new Thickness(16, 8, 16, 8), Background = Brushes.WhiteSmoke };
        root.Children.Add(title);

        var pay = new Button { Content = "Pay" };
        Grid.SetRow(pay, 1); // attached property: stored on the button, defined by Grid
        root.Children.Add(pay);

        Content = root;
        Console.WriteLine($"Margin: {root.Margin}; Grid.Row on button: {Grid.GetRow(pay)}");
    }
}
```

```text
Margin: 16,8,16,8; Grid.Row on button: 1
```

`Grid.SetRow(pay, 1)` — **присоединённое свойство** (attached property). Оно объявлено в `Grid`, а значение хранится на кнопке; в разметке это атрибут `Grid.Row="1"`. Так панель получает от дочерних элементов сведения о расположении, хотя у самой кнопки свойства `Row` нет. Здесь родитель — `StackPanel`, поэтому значение сохранено, но ни на что не влияет.

## Пространства имён и расширения разметки

Имя элемента надо сопоставить с типом .NET. Это делают объявления `xmlns` в корне. Атрибут `x:Class` там же называет класс code-behind, частью которого станет разметка:

| Объявление | Что даёт |
|---|---|
| `xmlns="…/xaml/presentation"` | элементы WPF: `Button`, `Grid` |
| `xmlns:x="…/winfx/2006/xaml"` | возможности самого XAML: `x:Class`, `x:Name`, `x:Key` |
| `xmlns:local="clr-namespace:OrderDesk"` | собственные классы проекта |

Значение в фигурных скобках — **расширение разметки** (markup extension): не строка для преобразования, а объект, который вычисляет значение.

| Расширение | Что возвращает |
|---|---|
| `{StaticResource Key}` | ресурс из словаря по ключу |
| `{x:Static local:Defaults.Title}` | значение статического члена |
| `{x:Null}` | `null` |
| `{Binding Path}` | привязку к свойству объекта ([05](../05-data-binding/basics.ru.md)) |

**Ресурс** — объект, объявленный один раз с ключом `x:Key` и используемый по ключу в любом месте ниже по дереву. **Привязка** (`Binding`) копирует значение свойства объекта-источника в свойство элемента; источник задаётся через `DataContext` элемента.

`Order.cs`:

```csharp
namespace OrderDesk;

public class Order
{
    public string Number { get; set; } = "";
    public string Customer { get; set; } = "";
    public decimal Total { get; set; }
}
```

`Defaults.cs`:

```csharp
namespace OrderDesk;

public static class Defaults
{
    public static string Title => "Order desk";
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="{x:Static local:Defaults.Title}" Width="400" Height="250">
    <Window.Resources>
        <local:Order x:Key="SampleOrder" Number="ORD-1001" Customer="Anna" Total="99.90" />
        <SolidColorBrush x:Key="AccentBrush" Color="SteelBlue" />
    </Window.Resources>

    <StackPanel Margin="16" DataContext="{StaticResource SampleOrder}">
        <TextBlock x:Name="NumberText" Text="{Binding Number}" Foreground="{StaticResource AccentBrush}" />
        <TextBlock x:Name="CustomerText" Text="{Binding Path=Customer}" />
        <TextBlock x:Name="TotalText" Text="{Binding Total, StringFormat={}{0:F2} EUR}" />
        <TextBlock x:Name="BraceText" Text="{}{not an extension}" />
        <TextBox x:Name="SearchBox" Text="{x:Null}" />
        <TextBlock x:Name="EchoText" Text="{Binding Text, ElementName=SearchBox}" />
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
            SearchBox.Text = "laptop";
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Number: {NumberText.Text}");
            Console.WriteLine($"Customer: {CustomerText.Text}");
            Console.WriteLine($"Total: {TotalText.Text}");
            Console.WriteLine($"Braces: {BraceText.Text}");
            Console.WriteLine($"Echo: {EchoText.Text}");
            Console.WriteLine($"Same brush instance: {ReferenceEquals(NumberText.Foreground, FindResource("AccentBrush"))}");
        };
    }
}
```

```text
Title: Order desk
Number: ORD-1001
Customer: Anna
Total: 99.90 EUR
Braces: {not an extension}
Echo: laptop
Same brush instance: True
```

- Объект `Order` создан разметкой: вызван конструктор без параметров, затем присвоены свойства.
- `{}` в начале строки отменяет разбор фигурных скобок как расширения.
- Все обращения к `AccentBrush` получают один и тот же экземпляр кисти.
- `Total` выведен с точкой при любых региональных настройках Windows: `StringFormat` в привязке по умолчанию использует культуру `en-US` (свойство `Language` элемента).
- `ElementName=SearchBox` привязывает к другому элементу окна.

## Когда использовать

**XAML подходит** для всего, что известно заранее: расположение элементов, стили, шаблоны, привязки. **Код удобнее**, когда число или вид элементов определяется данными во время работы, хотя и тогда чаще помогают шаблоны ([модуль 10](../10-templates/basics.ru.md)), а не создание элементов вручную.

| Способ | Плюс | Минус |
|---|---|---|
| XAML | структура видна, есть дизайнер, проверка при сборке | часть ошибок проявляется только при запуске |
| C# | циклы и условия, проверка типов | дерево интерфейса трудно читать |
| WinForms Designer | перетаскивание элементов | генерируемый код, абсолютные координаты |
| Razor ([Blazor](../../../blazor/overview.ru.md)) | разметка вместе с C# | HTML, а не объекты .NET |

## Попробуйте сами

<details>
<summary>Заменить в первом примере Margin="16,8" на Margin="4". Что напечатает первая строка?</summary>

`Margin: 4,4,4,4 (Thickness)`: одно число задаёт все четыре стороны.

</details>

<details>
<summary>Убрать {} перед {not an extension}. Что будет?</summary>

Сборка завершится ошибкой: разметка попытается найти расширение с именем `not`.

</details>

## Ошибки новичка

- ❌ Забытый `x:` в `Name` или `Key` → ✅ `x:Key` для ресурсов, `x:Name` для обращения из кода.
- ❌ Два элемента прямо внутри `Window` → ✅ у окна одно содержимое; нужна панель.
- ❌ Один и тот же цвет строкой в десяти местах → ✅ ресурс с ключом.

## Итоги

- Элемент XAML — объект .NET, атрибут — свойство или событие.
- Строки атрибутов превращают в нужный тип конвертеры, фигурные скобки вызывают расширения разметки.
- Присоединённые свойства объявляет один класс, а хранит другой объект.
- `xmlns` сопоставляет имена элементов с пространствами имён .NET.

**Дальше:** как панели решают, где окажется каждый элемент и какого он будет размера, — [03 · Компоновка](../03-layout/basics.ru.md).

## Связанные материалы

- [01 · Первое приложение](../01-first-app/basics.ru.md)
- [Рефлексия в C#](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)

## Источники

- [XAML overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/xaml/)
- [XAML syntax in detail](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/xaml-syntax-in-detail)
- [Markup extensions and WPF XAML](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/markup-extensions-and-wpf-xaml)
