---
title: "Элементы и содержимое: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 04-controls-and-content
part: 1
tags: [wpf, controls, content-model]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Элементы и содержимое: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Иерархия классов

Возможности элемента определяются тем, от кого он наследуется.

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        foreach (Type type in new[] { typeof(Button), typeof(ListBox), typeof(TextBlock), typeof(Grid), typeof(Rectangle) })
        {
            var chain = new List<string>();
            for (Type? t = type; t is not null && t != typeof(DependencyObject); t = t.BaseType)
            {
                chain.Add(t.Name);
            }

            Console.WriteLine(string.Join(" : ", chain));
        }
    }
}
```

```text
Button : ButtonBase : ContentControl : Control : FrameworkElement : UIElement : Visual
ListBox : Selector : ItemsControl : Control : FrameworkElement : UIElement : Visual
TextBlock : FrameworkElement : UIElement : Visual
Grid : Panel : FrameworkElement : UIElement : Visual
Rectangle : Shape : FrameworkElement : UIElement : Visual
```

| Класс | Что добавляет |
|---|---|
| `Visual` | отрисовка и проверка попадания |
| `UIElement` | ввод, события, компоновка, видимость |
| `FrameworkElement` | размеры, отступы, ресурсы, стили, `DataContext`, `Loaded` |
| `Control` | шаблон, шрифт, `Background`, `Padding`, фокус по Tab |
| `ContentControl` | один `Content` |
| `ItemsControl` / `Selector` | коллекция / выбор |

`TextBlock`, панели и фигуры **не** наследуются от `Control`: у них нет `ControlTemplate` и `Padding` в общем виде, и это делает их дешевле.

## Справочник элементов

| Группа | Элементы |
|---|---|
| кнопки | `Button`, `RepeatButton`, `ToggleButton`, `CheckBox`, `RadioButton` |
| ввод | `TextBox`, `PasswordBox`, `RichTextBox`, `Slider`, `DatePicker`, `Calendar` |
| выбор | `ComboBox`, `ListBox`, `ListView`, `TreeView`, `DataGrid`, `TabControl` |
| меню и панели | `Menu`, `ContextMenu`, `ToolBar`, `StatusBar`, `ToolTip`, `Popup` |
| контейнеры | `GroupBox`, `Expander`, `ScrollViewer`, `Border`, `Viewbox` |
| показ | `TextBlock`, `Label`, `Image`, `ProgressBar`, `MediaElement`, `FlowDocumentScrollViewer` |

`PasswordBox.Password` намеренно не является свойством зависимости: его нельзя привязать обычной привязкой, чтобы пароль не оседал в объектах интерфейса.

## Подвохи

1. `MaxLength` и `CharacterCasing` не ограничивают присваивание из кода.
2. `SelectionChanged` вложенного списка доходит до обработчика внешнего.
3. Объект без шаблона показывается именем типа.
4. `Popup`, `ContextMenu` и `ToolTip` живут в отдельном визуальном дереве, поэтому поиск по имени и наследуемый контекст там ведут себя иначе.
5. Один элемент не может быть содержимым двух родителей: это исключение.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| `TextBlock` | лёгкий | нет шаблона и клавиши доступа |
| `Label` | клавиша доступа, любое содержимое | тяжелее |
| `DataGrid` | редактирование, сортировка | сложное оформление |
| `ItemsControl` с шаблоном | полная свобода вида | нет выбора и прокрутки |

## Чек-лист code review

- `IsChecked` сравнивается с `true`.
- Обработчики выбора проверяют источник события или заменены привязкой.
- Проверка данных не держится только на свойствах ввода.
- У полей есть подписи и осмысленный порядок обхода.
- Столбцы `DataGrid` объявлены явно.
- Пароль не копируется в свойства модели без необходимости.

## Вопросы с собеседований

**1. Чем `ContentControl` отличается от `ItemsControl`?**

<details><summary>Ответ</summary>

Первый содержит один объект, второй — коллекцию и создаёт для каждого контейнер.

</details>

**2. Что будет, если в `Content` положить свой объект?**

<details><summary>Ответ</summary>

Покажется по шаблону данных, а без него — `ToString()`.

</details>

**3. Подвох: является ли `TextBlock` элементом управления?**

<details><summary>Ответ</summary>

Нет, он наследуется от `FrameworkElement`, а не от `Control`.

</details>

**4. Чем `SelectedItem` отличается от `SelectedValue`?**

<details><summary>Ответ</summary>

Объект целиком против свойства, названного в `SelectedValuePath`.

</details>

**5. Почему `IsChecked` имеет тип `bool?`?**

<details><summary>Ответ</summary>

Из-за третьего, неопределённого состояния.

</details>

**6. Как задаётся клавиша доступа?**

<details><summary>Ответ</summary>

Подчёркиванием перед буквой в содержимом: `_Save`.

</details>

**7. Почему пароль нельзя привязать напрямую?**

<details><summary>Ответ</summary>

`Password` — не свойство зависимости: это решение в пользу безопасности.

</details>

**8. Чем `ListBox` отличается от `ListView`?**

<details><summary>Ответ</summary>

`ListView` наследуется от `ListBox` и добавляет `View`, обычно `GridView` со столбцами.

</details>

**9. Подвох: ограничивает ли `MaxLength` присваивание `Text` из кода?**

<details><summary>Ответ</summary>

Нет, только ввод пользователя.

</details>

**10. Зачем `IsDefault` и `IsCancel`?**

<details><summary>Ответ</summary>

Кнопки срабатывают по Enter и Esc.

</details>

## Шпаргалка

```text
ContentControl: Content    ItemsControl: Items / ItemsSource
Selector: SelectedItem, SelectedIndex (-1), SelectedValue + SelectedValuePath
IsChecked is bool?         input limits apply to typing only
```

## Связанные материалы

- [10 · Шаблоны](../10-templates/expert.ru.md)
- [03 · Компоновка](../03-layout/expert.ru.md)

## Источники

- [Control library](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/control-library)
- [PasswordBox](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.passwordbox)
