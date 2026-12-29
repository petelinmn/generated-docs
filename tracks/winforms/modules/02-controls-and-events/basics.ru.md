---
title: "Элементы и события: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 02-controls-and-events
part: 1
tags: [winforms, controls, events, event-handler, designer]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Элементы и события: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Первое приложение](../01-first-app/basics.ru.md), [C#: события и лямбды](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В [первом модуле](../01-first-app/basics.ru.md) окно **OrderDesk** умело только открываться. Теперь оператор должен ввести имя клиента, нажать «Добавить» и увидеть заказ в списке. Для этого нужны **элементы управления** и **события** — способ, которым элемент сообщает программе: «меня нажали», «мой текст изменился».

После модуля можно собрать простую форму ввода кодом и понимать, что делает визуальный дизайнер Visual Studio.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `Program.cs` остаётся, меняется только `MainForm.cs`.

## Что такое событие

**Событие** — это список методов, которые элемент вызывает, когда что-то произошло. Подписка выполняется оператором `+=`. Как дверной звонок: кнопка не знает, кто в квартире; она только звонит, а что делать, решает тот, кто услышал.

```mermaid
sequenceDiagram
    participant U as user
    participant B as Button
    participant H as your handler
    U->>B: click
    B->>H: Click(sender, e)
    H-->>B: return
```

Метод-подписчик называют **обработчиком** (handler). У большинства событий WinForms он принимает два параметра: `sender` — объект, поднявший событие, и `e` — подробности. Для `Click` подробностей нет (`EventArgs`), для клавиатуры или мыши `e` содержит клавишу или координаты.

## Основные элементы

| Элемент | Для чего | Главное свойство | Главное событие |
|---|---|---|---|
| `Label` | надпись | `Text` | — |
| `TextBox` | ввод текста | `Text` | `TextChanged` |
| `Button` | действие | `Text`, `Enabled` | `Click` |
| `CheckBox` | да или нет | `Checked` | `CheckedChanged` |
| `ComboBox` | выбор из выпадающего списка | `Items`, `SelectedItem` | `SelectedIndexChanged` |
| `ListBox` | список строк | `Items`, `SelectedItem` | `SelectedIndexChanged` |
| `NumericUpDown` | число в заданных пределах | `Value`, `Minimum`, `Maximum` | `ValueChanged` |

## Форма ввода заказа

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private readonly TextBox _customer = new() { Location = new Point(12, 12), Width = 200 };
    private readonly Button _add = new() { Location = new Point(224, 11), Text = "Add", Enabled = false };
    private readonly ListBox _orders = new() { Location = new Point(12, 48), Size = new Size(287, 100) };

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(311, 160);
        Controls.AddRange(_customer, _add, _orders);
        AcceptButton = _add;

        _customer.TextChanged += (_, _) => _add.Enabled = !string.IsNullOrWhiteSpace(_customer.Text);
        _add.Click += OnAddClick;

        Shown += (_, _) =>
        {
            _add.PerformClick();
            Report("click while disabled");
            _customer.Text = "Anna";
            Report("name typed");
            _add.PerformClick();
            Report("click");
            _customer.Text = "Boris";
            _add.PerformClick();
            Report("second click");
        };
    }

    private void OnAddClick(object? sender, EventArgs e)
    {
        var button = (Button)sender!;
        _orders.Items.Add(_customer.Text);
        Console.WriteLine($"  handler: sender is \"{button.Text}\" button");
        _customer.Clear();
    }

    private void Report(string step) =>
        Console.WriteLine($"{step,-21} enabled={_add.Enabled,-5} orders={_orders.Items.Count}");
}
```

Метод `PerformClick` нажимает кнопку из кода — здесь он заменяет пользователя, чтобы результат был виден в консоли.

```text
click while disabled  enabled=False orders=0
name typed            enabled=True  orders=0
  handler: sender is "Add" button
click                 enabled=False orders=1
  handler: sender is "Add" button
second click          enabled=False orders=2
```

- Первый `PerformClick` не дал ничего: у отключённой кнопки (`Enabled = false`) щелчка нет.
- Присваивание `_customer.Text` из кода подняло `TextChanged`, и кнопка включилась. Событие приходит независимо от того, кто изменил текст.
- В обработчике `sender` — это сама кнопка; его приводят к нужному типу.
- `_customer.Clear()` снова вызвал `TextChanged`, и кнопка отключилась.
- `AcceptButton` назначает кнопку, которую «нажимает» клавиша Enter.

## События изменения значения

У элементов выбора есть особенности, которые стоит увидеть один раз.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(320, 160);

        var urgent = new CheckBox { Text = "Urgent", Location = new Point(12, 12) };
        var city = new ComboBox { Location = new Point(12, 44), DropDownStyle = ComboBoxStyle.DropDownList };
        var quantity = new NumericUpDown { Location = new Point(12, 80), Minimum = 1, Maximum = 10 };
        Controls.AddRange(urgent, city, quantity);

        urgent.CheckedChanged += (_, _) => Console.WriteLine($"CheckedChanged: {urgent.Checked}");
        city.SelectedIndexChanged += (_, _) => Console.WriteLine($"SelectedIndexChanged: {city.SelectedItem}");
        quantity.ValueChanged += (_, _) => Console.WriteLine($"ValueChanged: {quantity.Value}");

        Shown += (_, _) =>
        {
            urgent.Checked = true;
            city.Items.AddRange("Moscow", "Kazan");
            city.SelectedIndex = 1;
            city.SelectedIndex = 1;
            quantity.Value = 3;
            try
            {
                quantity.Value = 50;
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine($"50 rejected, value is still {quantity.Value}");
            }
        };
    }
}
```

```text
CheckedChanged: True
SelectedIndexChanged: Kazan
ValueChanged: 3
50 rejected, value is still 3
```

- `SelectedIndexChanged` пришло при присваивании из кода, но **не** пришло при повторном присваивании того же значения: событие сообщает об изменении.
- `ComboBoxStyle.DropDownList` запрещает вводить своё значение — только выбрать из списка.
- `NumericUpDown` не принимает значение вне `Minimum`–`Maximum`: из кода это исключение.

## Дизайнер и Designer.cs

В Visual Studio формы обычно собирают мышью в **дизайнере**: элементы перетаскивают на форму, свойства задают в окне Properties, двойной щелчок по кнопке создаёт обработчик. Дизайнер не хранит отдельный файл разметки — он пишет обычный C# в метод `InitializeComponent`. Класс формы разделён на две `partial`-части: в `MainForm.Designer.cs` — то, что создал дизайнер, в `MainForm.cs` — ваш код.

`MainForm.Designer.cs`:

```csharp
namespace OrderDesk;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Button saveButton;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        saveButton = new Button();
        SuspendLayout();
        saveButton.Location = new Point(12, 12);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(94, 29);
        saveButton.Text = "Save";
        saveButton.Click += saveButton_Click;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(320, 120);
        Controls.Add(saveButton);
        Text = "Order desk";
        ResumeLayout(false);
    }
}
```

`MainForm.cs`:

```csharp
namespace OrderDesk;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        Shown += (_, _) => saveButton.PerformClick();
    }

    private void saveButton_Click(object? sender, EventArgs e) =>
        Console.WriteLine($"{saveButton.Name}: saved");
}
```

```text
saveButton: saved
```

- Каждый элемент — поле класса, поэтому он доступен во всех методах формы.
- `Name` совпадает с именем поля: по нему дизайнер и код находят элемент.
- Подписка `saveButton.Click += saveButton_Click` находится в `Designer.cs`, а сам метод — в вашем файле.
- `Designer.cs` дизайнер переписывает при каждом изменении формы. Свои вычисления, циклы и условия туда не пишут: они пропадут или сломают дизайнер.

## Когда использовать

| Способ сборки формы | Подходит | Не подходит |
|---|---|---|
| дизайнер | обычные формы с постоянным набором элементов | элементы, число которых зависит от данных |
| код | динамические формы, примеры, общие части | большие формы с точным расположением |

Для множества однотипных строк не создают сотни элементов, а берут `ListBox`, `ListView` или [`DataGridView`](../07-datagridview/basics.ru.md).

## Попробуйте сами

<details><summary>Подписать <code>_add.Click += OnAddClick</code> два раза. Что появится в списке после одного щелчка?</summary>

Две строки: первая с именем, вторая пустая. Обработчик вызван дважды, а после первого вызова поле уже очищено.

</details>

<details><summary>Заменить <code>IsNullOrWhiteSpace</code> на <code>IsNullOrEmpty</code>. Что изменится?</summary>

Имя из одних пробелов включит кнопку, и пустой по смыслу заказ попадёт в список.

</details>

<details><summary>Установить <code>urgent.Checked = true</code> ещё раз. Придёт ли событие?</summary>

Нет: значение не изменилось.

</details>

## Ошибки новичка

- ❌ Писать `_add.Click += OnAddClick()` → ✅ без скобок: передаётся сам метод.
- ❌ Править `Designer.cs` руками ради логики → ✅ писать в `MainForm.cs`.
- ❌ Подписываться в методе, который вызывается много раз → ✅ один раз в конструкторе.
- ❌ Оставлять имена `button1`, `textBox3` → ✅ называть по смыслу.

## Итоги

- Элемент — объект со свойствами и событиями; обработчик подписывают через `+=`.
- `sender` говорит, кто поднял событие, `e` — подробности.
- События изменения приходят и при изменении из кода, но не при присваивании того же значения.
- Дизайнер пишет C# в `Designer.cs`; логика живёт в основном файле формы.

**Дальше:** элементы стоят по координатам и не двигаются при растяжении окна. Как это исправить — [03 · Компоновка](../03-layout/basics.ru.md).

## Связанные материалы

- [C#: делегаты и события](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md)
- [WPF: элементы и содержимое](../../../wpf/modules/04-controls-and-content/basics.ru.md)

## Источники

- [Events overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/forms/events)
- [Control.Click](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.click)
- [ComboBox](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.combobox)
