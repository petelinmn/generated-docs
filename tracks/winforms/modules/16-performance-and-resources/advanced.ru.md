---
title: "Производительность и ресурсы: продвинутая теория"
lang: ru
track: winforms
kind: module
doc: advanced
slug: 16-performance-and-resources
part: 3
tags: [winforms, performance, memory-leak, idisposable, gdi-objects]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Производительность и ресурсы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Компоновка, массовые изменения, объекты окон

Каждое добавление элемента пересчитывает компоновку. `SuspendLayout` откладывает пересчёт, `AddRange` добавляет разом. Каждый элемент — ещё и окно, то есть объект USER, а их у процесса по умолчанию не больше 10 000.

`MainForm.cs`:

```csharp
using System.Runtime.InteropServices;

namespace OrderDesk;

public class MainForm : Form
{
    [DllImport("user32.dll")]
    private static extern int GetGuiResources(IntPtr process, int kind);

    // 1 = USER objects: windows, menus, cursors.
    private static int UserObjects() => GetGuiResources(System.Diagnostics.Process.GetCurrentProcess().Handle, 1);

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(300, 300);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };
        var list = new ListBox { Dock = DockStyle.Right, Width = 100 };
        Controls.Add(panel);
        Controls.Add(list);

        Shown += (_, _) =>
        {
            var layouts = 0;
            panel.Layout += (_, _) => layouts++;

            for (var i = 0; i < 200; i++) panel.Controls.Add(new Label { Text = $"order {i}" });
            Console.WriteLine($"layout passes without SuspendLayout: {layouts}");

            var before = UserObjects();
            foreach (var control in panel.Controls.Cast<Control>().ToArray()) panel.Controls.Remove(control);
            Console.WriteLine($"after Remove: USER objects freed = {before - UserObjects() >= 200}");

            layouts = 0;
            panel.SuspendLayout();
            var labels = Enumerable.Range(0, 200).Select(i => new Label { Text = $"order {i}" }).ToArray();
            panel.Controls.AddRange(labels);
            panel.ResumeLayout();
            Console.WriteLine($"layout passes with SuspendLayout: {layouts}");

            before = UserObjects();
            while (panel.Controls.Count > 0) panel.Controls[0].Dispose();
            Console.WriteLine($"after Dispose: USER objects freed = {before - UserObjects() >= 200}");

            list.BeginUpdate();
            for (var i = 0; i < 10_000; i++) list.Items.Add($"order {i}");
            list.EndUpdate();
            Console.WriteLine($"items: {list.Items.Count}");
        };
    }
}
```

```text
layout passes without SuspendLayout: 400
after Remove: USER objects freed = False
layout passes with SuspendLayout: 2
after Dispose: USER objects freed = True
items: 10000
```

- 200 добавлений дали 400 проходов компоновки, с `SuspendLayout` и `AddRange` — 2.
- `Controls.Remove` не уничтожает окно: объекты USER не освободились. `Dispose` освобождает и убирает из коллекции.
- Цикл `while` с `Controls[0].Dispose()` обходит ловушку: `foreach` по коллекции с освобождением пропускает элементы.
- 10 000 строк в `ListBox` — это не 10 000 окон: список рисует их сам.

## Что ещё тормозит

| Симптом | Причина | Решение |
|---|---|---|
| окно замирает | работа в UI-потоке | [`await`](../10-threading-and-async/basics.ru.md) |
| долгое открытие формы | всё грузится в конструкторе | грузить после показа, по вкладкам |
| мерцание | перерисовка без буфера | `DoubleBuffered` |
| тормозит большая таблица | все строки в памяти, авторазмер | [виртуальный режим](../07-datagridview/advanced.ru.md) |

## Лучшие практики

- Модальные формы — в `using`.
- Поля с `IDisposable`, созданные формой, освобождать в `Dispose(bool)` или `FormClosed`.
- Наблюдать за счётчиками USER и GDI в диспетчере задач (колонки «Объекты USER», «Объекты GDI»).
- Картинки из файлов не держать дольше нужного.

## Частые ошибки

- ❌ Сотни `Panel` и `Label` вместо таблицы или рисования.
- ❌ `Image.FromFile` без `Dispose` — файл остаётся заблокированным.
- ❌ `GC.Collect()` как «лечение».

## Сравнение с другими треками

В WPF элементы не являются окнами, и тысяч объектов USER не бывает, но утечки через события те же.

## Связанные материалы

- [12 · Рисование GDI+](../12-drawing/advanced.ru.md)

## Источники

- [User objects](https://learn.microsoft.com/en-us/windows/win32/sysinfo/user-objects)
- [Control.SuspendLayout](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.suspendlayout)
