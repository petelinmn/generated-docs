---
title: "Свои элементы управления: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 11-custom-controls
part: 2
tags: [winforms, usercontrol, custom-control, designer, component]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Свои элементы управления: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Элементы и события](../02-controls-and-events/basics.ru.md), [03 · Компоновка](../03-layout/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Поле количества с кнопками «−» и «+» нужно и в карточке заказа, и в форме редактирования **OrderDesk**. Копировать три элемента и их обработчики в каждую форму — значит чинить ошибки дважды. После модуля можно собрать из них один элемент со свойством и событием.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `Program.cs` остаётся, меняется только `MainForm.cs`.

## Составной элемент

**`UserControl`** — контейнер, который проектируют как форму, а используют как обычный элемент. Внутренние кнопки и надпись скрыты; снаружи виден только смысл: значение и сообщение о его изменении.

```mermaid
flowchart LR
    F["MainForm"] -->|Value| Q["QuantityBox"]
    Q -->|ValueChanged| F
    Q --> M["- button"]
    Q --> L["label"]
    Q --> P["+ button"]
```

Как розетка: пользуются двумя отверстиями, не зная о проводке за стеной.

`MainForm.cs`:

```csharp
using System.ComponentModel;

namespace OrderDesk;

public class QuantityBox : UserControl
{
    private readonly Button _minus = new() { Text = "-", Width = 30, Dock = DockStyle.Left };
    private readonly Button _plus = new() { Text = "+", Width = 30, Dock = DockStyle.Right };
    private readonly Label _label = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
    private int _value;

    public QuantityBox()
    {
        Size = new Size(120, 27);
        Controls.Add(_label);
        Controls.Add(_minus);
        Controls.Add(_plus);
        _minus.Click += (_, _) => Value--;
        _plus.Click += (_, _) => Value++;
        _label.Text = "0";
    }

    [Category("Behavior"), Description("The ordered quantity."), DefaultValue(0)]
    public int Value
    {
        get => _value;
        set
        {
            var next = Math.Max(0, value);
            if (next == _value) return;
            _value = next;
            _label.Text = next.ToString();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? ValueChanged;

    public void Press(bool plus) => (plus ? _plus : _minus).PerformClick();
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var box = new QuantityBox { Location = new Point(12, 12) };
        box.ValueChanged += (_, _) => Console.WriteLine($"  ValueChanged: {box.Value}");
        Controls.Add(box);

        Shown += (_, _) =>
        {
            box.Press(plus: true);
            box.Press(plus: true);
            box.Press(plus: false);
            box.Value = -5;
            box.Value = 0;
            var property = TypeDescriptor.GetProperties(box)[nameof(QuantityBox.Value)]!;
            Console.WriteLine($"designer: category={property.Category}, serialize={property.ShouldSerializeValue(box)}");
            box.Value = 3;
            Console.WriteLine($"designer: serialize={property.ShouldSerializeValue(box)}");
        };
    }
}
```

```text
  ValueChanged: 1
  ValueChanged: 2
  ValueChanged: 1
  ValueChanged: 0
designer: category=Behavior, serialize=False
  ValueChanged: 3
designer: serialize=True
```

- Свойство `Value` ограничивает значение снизу и поднимает `ValueChanged` только при настоящем изменении: присваивания `-5` и `0` после нуля ничего не напечатали.
- Расположение внутри задано через `Dock`, поэтому элемент можно растягивать.
- `Category` и `Description` показываются в окне свойств дизайнера.
- `DefaultValue(0)` говорит дизайнеру не записывать значение, пока оно равно умолчанию: `serialize=False`, после `Value = 3` — `True`.
- Метод `Press` нужен только примеру, чтобы нажать внутренние кнопки.

В Visual Studio такой элемент создают командой Add → User Control; после сборки проекта он появляется в Toolbox, и его перетаскивают на форму.

## Когда использовать

| Вид | Подходит | Не подходит |
|---|---|---|
| `UserControl` | блок из нескольких элементов | изменить поведение одного элемента |
| наследник элемента | поле только для цифр, своя кнопка | объединить несколько элементов |
| наследник `Control` с `OnPaint` | диаграмма, индикатор | всё, что уже есть готовым |

## Попробуйте сами

<details><summary>Убрать проверку <code>if (next == _value) return;</code>. Что изменится в выводе?</summary>

Присваивания <code>-5</code> и <code>0</code> тоже напечатают <code>ValueChanged: 0</code>.

</details>

<details><summary>Добавить свойство <code>Maximum</code>. Что ещё нужно сделать, чтобы проект собрался?</summary>

Настроить сериализацию: <code>DefaultValue</code> или <code>DesignerSerializationVisibility</code>, иначе ошибка <code>WFO1000</code>.

</details>

## Ошибки новичка

- ❌ Открывать наружу внутренние кнопки → ✅ свойства и события.
- ❌ Жёсткие координаты внутри → ✅ `Dock`, `TableLayoutPanel`.
- ❌ Элемент, знающий о конкретной форме → ✅ события.

## Итоги

- `UserControl` объединяет элементы в один.
- Интерфейс элемента — свойства и события.
- Атрибуты настраивают поведение дизайнера.
- Событие изменения поднимают только при изменении.

**Дальше:** для диаграммы продаж готовых элементов нет — её придётся нарисовать: [12 · Рисование GDI+](../12-drawing/basics.ru.md).

## Связанные материалы

- [WPF: свои элементы управления](../../../wpf/modules/15-custom-controls/basics.ru.md)

## Источники

- [User control overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls-design/usercontrol-overview)
- [Custom controls](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls-design/overview)
