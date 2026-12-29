---
title: "Компоновка: продвинутая теория"
lang: ru
track: winforms
kind: module
doc: advanced
slug: 03-layout
part: 1
tags: [winforms, layout, anchor, dock, high-dpi]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Компоновка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## SplitContainer

`SplitContainer` даёт две области с разделителем, который двигает пользователь. `FixedPanel` выбирает, какая из них не растягивается; `MinimumSize` формы не даёт сжать окно до бессмысленного размера.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(400, 200);
        MinimumSize = new Size(300, 200);

        var split = new SplitContainer { Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel1, SplitterDistance = 120 };
        Controls.Add(split);

        Shown += (_, _) =>
        {
            Report();
            ClientSize = new Size(600, 200);
            Report();
            Width = 100;
            Console.WriteLine($"asked for width 100, got {Width}");
        };

        void Report() => Console.WriteLine($"left={split.Panel1.Width}, right={split.Panel2.Width}");
    }
}
```

```text
left=120, right=276
left=120, right=476
asked for width 100, got 300
```

## Приостановка компоновки

Каждое добавление элемента запускает пересчёт. При массовом заполнении его приостанавливают.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(300, 300);

        Shown += (_, _) =>
        {
            Fill(suspend: false);
            Fill(suspend: true);
        };
    }

    private void Fill(bool suspend)
    {
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill };
        Controls.Add(panel);
        var layouts = 0;
        panel.Layout += (_, _) => layouts++;

        if (suspend) panel.SuspendLayout();
        for (var i = 0; i < 100; i++)
            panel.Controls.Add(new Label { Text = i.ToString(), AutoSize = true });
        if (suspend) panel.ResumeLayout();

        Console.WriteLine($"suspend={suspend,-5} layout passes={layouts}");
        Controls.Remove(panel);
        panel.Dispose();
    }
}
```

```text
suspend=False layout passes=100
suspend=True  layout passes=1
```

Сто проходов против одного. `SuspendLayout` действует только на тот контейнер, у которого вызван: для вложенных панелей его вызывают отдельно. `ResumeLayout(false)` снимает приостановку, не выполняя компоновку сразу.

## AutoScaleMode и режимы DPI

| `AutoScaleMode` | Коэффициент |
|---|---|
| `Font` (ставит дизайнер) | отношение размеров шрифта |
| `Dpi` | отношение DPI |
| `None` | без масштабирования |

Отдельно задаётся **режим DPI процесса**: `DpiUnaware` (Windows растягивает картинку, текст размыт), `SystemAware` (по умолчанию: чётко при DPI главного экрана), `PerMonitorV2` (пересчёт при переносе окна на другой монитор). Подробно — [13 · DPI и темы](../13-dpi-and-theming/basics.ru.md).

## Лучшие практики

- Один каркас на `Dock`, внутри — таблицы.
- Подписи и кнопки с `AutoSize`.
- `MinimumSize` у окна.
- Отступы задавать `Margin` и `Padding`, а не пустыми элементами.

## Частые ошибки

- ❌ `Anchor` на элементе внутри панели, которая сама не растягивается.
- ❌ `Anchor` и `Dock` вместе: действует только то, что задано последним.
- ❌ `AutoSize` у контейнера и `Dock = Fill` у ребёнка одновременно.

## Сравнение с другими треками

`FlowLayoutPanel` напоминает flexbox с переносом, `TableLayoutPanel` — CSS grid с упрощёнными размерами.

## Связанные материалы

- [WPF: компоновка, продвинутая](../../../wpf/modules/03-layout/advanced.ru.md)

## Источники

- [SplitContainer](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.splitcontainer)
- [High DPI support in Windows Forms](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/high-dpi-support-in-windows-forms)
