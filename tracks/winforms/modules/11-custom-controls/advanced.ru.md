---
title: "Свои элементы управления: продвинутая теория"
lang: ru
track: winforms
kind: module
doc: advanced
slug: 11-custom-controls
part: 2
tags: [winforms, usercontrol, custom-control, designer, component]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Свои элементы управления: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Наследование готового элемента

Чтобы изменить поведение, переопределяют метод `OnXxx`, который поднимает событие. Вызов `base.OnXxx` обязателен: без него подписчики не получат событие.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class DigitsBox : TextBox
{
    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            e.Handled = true;
        base.OnKeyPress(e); // subscribers still get the event
    }

    public void Type(string text)
    {
        foreach (var c in text)
        {
            var e = new KeyPressEventArgs(c);
            OnKeyPress(e);
            if (!e.Handled) AppendText(c.ToString());
        }
    }
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var box = new DigitsBox { Location = new Point(12, 12), Name = "quantity" };
        var seen = 0;
        box.KeyPress += (_, _) => seen++;
        Controls.Add(box);

        Shown += (_, _) =>
        {
            box.Type("1a2b3");
            Console.WriteLine($"text={box.Text}, events={seen}");
            Console.WriteLine($"is TextBox: {box is TextBox}");
            box.Text = "abc";
            Console.WriteLine($"set from code: {box.Text}");
        };
    }
}
```

```text
text=123, events=5
is TextBox: True
set from code: abc
```

- Буквы отсеяны, но событие `KeyPress` получили все пять нажатий.
- Присваивание `Text` из кода фильтр не проходит: это ограничение ввода, а не значения. Вставка из буфера тоже его обходит.

## Свойства и дизайнер

Дизайнер сохраняет публичные свойства в `InitializeComponent`. С .NET 9 анализатор требует явно сказать, что делать: иначе ошибка `WFO1000`.

| Что указать | Когда |
|---|---|
| `[DefaultValue(x)]` | простое значение с умолчанием |
| `ShouldSerializeName()` и `ResetName()` | умолчание не выразить константой |
| `[DesignerSerializationVisibility(Hidden)]` | значение задаётся только кодом |
| `[Browsable(false)]` | скрыть из окна свойств |

## Лучшие практики

- Конструктор работает и в дизайнере: без базы, сети и файлов.
- События называть по смыслу и поднимать из `protected virtual OnXxx`.
- Свой элемент освобождает только то, что сам создал и не добавил в `Controls`.
- Общие элементы выносить в библиотеку классов с `UseWindowsForms`.

## Частые ошибки

- ❌ Забытый `base.OnXxx`.
- ❌ Подписка на собственное событие вместо переопределения.
- ❌ Обращение к службам в конструкторе, ломающее дизайнер.

## Сравнение с другими треками

В WPF внешний вид готового элемента меняют шаблоном, не трогая класс. В WinForms для другого вида обычно нужен наследник, рисующий себя сам.

## Связанные материалы

- [12 · Рисование GDI+](../12-drawing/basics.ru.md)

## Источники

- [DesignerSerializationVisibilityAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.designerserializationvisibilityattribute)
- [WFO1000](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/compiler-messages/wfo1000)
