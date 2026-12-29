---
title: "Списки и ввод: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 04-lists-and-input
part: 1
tags: [winforms, listview, treeview, combobox, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Списки и ввод: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Элементы и события](../02-controls-and-events/basics.ru.md), [03 · Компоновка](../03-layout/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В прошлых модулях список заказов **OrderDesk** был простым `ListBox`: одна строка текста на заказ. Оператору нужны колонки «клиент, город, сумма», дерево категорий товаров и поля, в которые трудно ввести ерунду. После модуля можно выбрать подходящий элемент для списка и для ввода и настроить удобную работу с клавиатуры.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `Program.cs` остаётся, меняется только `MainForm.cs`.

## Общая картина

Список — это контейнер объектов-строк. `ListBox` хранит любые объекты и показывает одну колонку. `ListView` хранит `ListViewItem`: первая колонка — текст самого элемента, остальные — его `SubItems`. `TreeView` хранит узлы `TreeNode`, у каждого своя коллекция дочерних узлов.

```mermaid
flowchart TD
    TV["TreeView"] --> N1["TreeNode: Books"] --> N2["TreeNode: Science"]
    LV["ListView"] --> I["ListViewItem (column 1, Tag)"] --> S["SubItems (columns 2, 3)"]
```

Как каталог и таблица в проводнике: слева дерево папок, справа содержимое со столбцами.

## Колонки и дерево

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private readonly ListView _orders = new() { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true };
    private readonly TreeView _categories = new() { Dock = DockStyle.Left, Width = 140 };

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(520, 220);
        Controls.Add(_orders);
        Controls.Add(_categories);

        _orders.Columns.Add("Customer", 160);
        _orders.Columns.Add("City", 100);
        _orders.Columns.Add("Total", 80, HorizontalAlignment.Right);
        AddOrder("Anna", "Kazan", 120.50m);
        AddOrder("Boris", "Moscow", 80m);

        var books = _categories.Nodes.Add("Books");
        books.Nodes.Add("Fiction");
        books.Nodes.Add("Science");
        _categories.Nodes.Add("Games");

        _categories.AfterSelect += (_, e) => Console.WriteLine($"category: {e.Node!.FullPath}, level {e.Node.Level}");

        Shown += (_, _) =>
        {
            _categories.SelectedNode = books.Nodes[1];
            _orders.Items[1].Selected = true;
            var row = _orders.SelectedItems[0];
            Console.WriteLine($"row: {row.Text} | {row.SubItems[1].Text} | {row.SubItems[2].Text}");
            Console.WriteLine($"tag type: {row.Tag!.GetType().Name}");
            Console.WriteLine($"rows: {_orders.Items.Count}, root nodes: {_categories.Nodes.Count}, all nodes: {_categories.GetNodeCount(true)}");
        };
    }

    private void AddOrder(string customer, string city, decimal total)
    {
        var item = new ListViewItem([customer, city, total.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)])
        {
            Tag = new Order(customer, city, total)
        };
        _orders.Items.Add(item);
    }

    private sealed record Order(string Customer, string City, decimal Total);
}
```

```text
category: Books\Science, level 1
row: Boris | Moscow | 80.00
tag type: Order
rows: 2, root nodes: 2, all nodes: 4
```

- `View.Details` включает колонки; без него `ListView` показывает значки или простой список.
- Порядок `Controls.Add` важен для `Dock`: элемент с `Fill` добавляют первым ([модуль 03](../03-layout/basics.ru.md)).
- В `Tag` лежит сам объект `Order`. Текст колонок — это только представление; данные берут из `Tag`, а не разбирают строки обратно.
- `FullPath` узла склеивается из текстов предков, `Level` считается от нуля.
- `Nodes.Count` — только прямые потомки, `GetNodeCount(true)` — все.

## Поля ввода под тип данных

| Данные | Элемент | Что не даст ввести |
|---|---|---|
| выбор из набора | `ComboBox` (`DropDownList`) | значение не из списка |
| текст по шаблону | `MaskedTextBox` | буквы вместо цифр |
| число | `NumericUpDown` | выход за пределы |
| дата | `DateTimePicker` | несуществующую дату |
| да или нет | `CheckBox` | — |
| один из нескольких вариантов | `RadioButton` в общем контейнере | два сразу |

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private sealed record City(int Id, string Name);

    private readonly ComboBox _city = new() { Location = new Point(12, 12), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly MaskedTextBox _phone = new() { Location = new Point(12, 44), Width = 180, Mask = "+7 (000) 000-00-00" };
    private readonly DateTimePicker _date = new() { Location = new Point(12, 76), Width = 180 };

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(210, 120);
        Controls.AddRange(_city, _phone, _date);

        _city.DisplayMember = nameof(City.Name);
        _city.ValueMember = nameof(City.Id);
        _city.Items.AddRange(new City(10, "Kazan"), new City(20, "Moscow"));
        _date.MinDate = new DateTime(2027, 1, 1);

        Shown += (_, _) =>
        {
            _city.SelectedIndex = 1;
            var city = (City)_city.SelectedItem!;
            Console.WriteLine($"shown: {_city.Text}, id {city.Id}");

            _phone.Text = "9123";
            Console.WriteLine($"phone: '{_phone.Text}' complete={_phone.MaskCompleted}");
            _phone.Text = "9123456789";
            Console.WriteLine($"phone: '{_phone.Text}' complete={_phone.MaskCompleted}");

            _date.Value = new DateTime(2027, 3, 5);
            Console.WriteLine($"date: {_date.Value:yyyy-MM-dd}");
            try
            {
                _date.Value = new DateTime(2026, 1, 1);
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("date before MinDate: ArgumentOutOfRangeException");
            }
        };
    }
}
```

```text
shown: Moscow, id 20
phone: '+7 (912) 3  -  -' complete=False
phone: '+7 (912) 345-67-89' complete=True
date: 2027-03-05
date before MinDate: ArgumentOutOfRangeException
```

- `DisplayMember` — имя свойства, которое показывается; `SelectedItem` возвращает весь объект `City`, поэтому `Id` доступен без поиска.
- В маске `0` — обязательная цифра. Неполный ввод не отвергается: в `Text` остаются пустые позиции, а `MaskCompleted` равен `false`. Проверять его нужно самим ([модуль 08](../08-validation/basics.ru.md)).
- `DateTimePicker` не принимает дату раньше `MinDate`: из кода это исключение.

## Фокус и клавиатура

**Фокус** — это элемент, который получает нажатия клавиш. Оператор, вводящий сотни заказов, не тянется к мышке: Tab переходит к следующему полю, Alt + буква — к конкретному. Порядок задаёт `TabIndex`, букву — знак `&` перед ней. Мнемоника у `Label` переводит фокус на следующий по `TabIndex` элемент, потому что сама надпись фокус не принимает.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(260, 130);

        // Controls are added in one order, TabIndex sets another.
        var save = new Button { Name = "save", Text = "&Save", Location = new Point(12, 76), TabIndex = 4 };
        var cityLabel = new Label { Text = "C&ity", Location = new Point(12, 47), AutoSize = true, TabIndex = 2 };
        var city = new TextBox { Name = "city", Location = new Point(90, 44), TabIndex = 3 };
        var nameLabel = new Label { Text = "&Customer", Location = new Point(12, 15), AutoSize = true, TabIndex = 0 };
        var name = new TextBox { Name = "name", Location = new Point(90, 12), TabIndex = 1 };
        Controls.AddRange(save, cityLabel, city, nameLabel, name);

        foreach (Control control in new Control[] { name, city, save })
        {
            control.Enter += (s, _) => Console.WriteLine($"  Enter {((Control)s!).Name}");
            control.Leave += (s, _) => Console.WriteLine($"  Leave {((Control)s!).Name}");
        }

        Shown += (_, _) =>
        {
            Console.WriteLine($"focused at start: {ActiveControl?.Name}");
            Console.WriteLine("Tab:");
            SelectNextControl(ActiveControl, true, true, true, true);
            Console.WriteLine("Tab:");
            SelectNextControl(ActiveControl, true, true, true, true);
            Console.WriteLine("Alt+I:");
            ProcessMnemonic('i');
            Console.WriteLine($"focused at end: {ActiveControl?.Name}");
        };
    }

    private void ProcessMnemonic(char key) => ProcessDialogChar(key);
}
```

`SelectNextControl` здесь делает то же, что клавиша Tab, а `ProcessDialogChar` — то же, что Alt + буква.

```text
  Enter name
focused at start: name
Tab:
  Leave name
  Enter city
Tab:
  Leave city
  Enter save
Alt+I:
  Leave save
  Enter city
focused at end: city
```

- Элементы добавлены на форму в другом порядке, но обход идёт по `TabIndex`: `name`, `city`, `save`.
- `Enter` и `Leave` приходят при получении и потере фокуса. Первый `Enter` случился ещё до `Shown`.
- Alt+I — мнемоника надписи `C&ity`: фокус ушёл в поле `city`, следующее после надписи.

## Когда использовать

| Элемент | Подходит | Не подходит, лучше взять |
|---|---|---|
| `ListBox` | короткий список строк | колонки — `ListView` |
| `ListView` | просмотр строк с колонками, значки | редактирование ячеек — `DataGridView` |
| `TreeView` | иерархия: папки, категории | плоские данные — `ListView` |
| `ComboBox` | выбор из десятков вариантов | 2–4 варианта — `RadioButton` |

## Попробуйте сами

<details><summary>Убрать <code>FullRowSelect = true</code>. Как изменится выделение?</summary>

Подсвечиваться и реагировать на щелчок будет только первая колонка.

</details>

<details><summary>Задать <code>DropDownStyle = ComboBoxStyle.DropDown</code>. Что станет возможным?</summary>

Пользователь сможет напечатать город, которого нет в списке; `SelectedItem` тогда будет `null`, а текст — в `Text`.

</details>

<details><summary>Поменять местами <code>TabIndex</code> у <code>name</code> и <code>city</code>. С какого поля начнётся ввод?</summary>

С `city`: фокус при открытии получает элемент с наименьшим `TabIndex` среди тех, что его принимают.

</details>

## Ошибки новичка

- ❌ Разбирать текст колонки обратно в число → ✅ хранить объект в `Tag`.
- ❌ Оставлять порядок Tab «как получилось» → ✅ задать `TabIndex`.
- ❌ Свободный `TextBox` для города или даты → ✅ поле под тип данных.

## Итоги

- `ListView` показывает колонки, `TreeView` — иерархию, данные связывают со строкой через `Tag`.
- Специализированные поля не пускают часть неверных значений, но не заменяют проверку.
- `TabIndex` и мнемоники делают форму удобной с клавиатуры.

**Дальше:** все поля пока на главной форме. Редактировать заказ удобнее в отдельном окне — [05 · Окна и диалоги](../05-forms-and-dialogs/basics.ru.md).

## Связанные материалы

- [WPF: списки и шаблоны](../../../wpf/modules/11-items-and-collections/basics.ru.md)

## Источники

- [ListView control](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/listview-control-windows-forms)
- [TreeView class](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.treeview)
- [MaskedTextBox.Mask](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.maskedtextbox.mask)
- [Control.TabIndex](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.tabindex)
