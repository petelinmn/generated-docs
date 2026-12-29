---
title: "Компоновка: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 03-layout
part: 1
tags: [winforms, layout, anchor, dock, high-dpi]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Компоновка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Элементы и события](../02-controls-and-events/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Оператор разворачивает **OrderDesk** на весь экран — а поля и кнопки остаются маленьким островком в левом верхнем углу. Открывает на ноутбуке с увеличенным масштабом — подписи обрезаны. Причина в том, что элементы расставлены по жёстким координатам (`Location`, `Size`), а окно и экран бывают разными.

После этого модуля можно собрать форму, которая растягивается вместе с окном, и понимать, что происходит при масштабе экрана 125% и выше.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## Три способа расположить элементы

| Способ | Идея | Когда |
|---|---|---|
| `Anchor` | сохранять расстояние до краёв | отдельные элементы на простой форме |
| `Dock` | прилипнуть к краю или занять остаток | панели инструментов, строка состояния, главная область |
| панели-контейнеры | панель сама расставляет детей | формы ввода, наборы кнопок |

```mermaid
flowchart TD
    F["Form"] --> T["Dock = Top: toolbar"]
    F --> M["Dock = Fill: TableLayoutPanel"]
    F --> B["Dock = Bottom: status bar"]
    M --> L["labels and boxes in cells"]
```

Свойства, влияющие на расположение, задаются на самом элементе, а считает их **контейнер** — тот, в чьей коллекции `Controls` элемент лежит.

## Anchor

`Anchor` перечисляет края контейнера, расстояние до которых должно сохраняться. По умолчанию это `Top | Left`: элемент стоит на месте. Два противоположных края (`Left | Right`) растягивают элемент; только правый и нижний заставляют его ехать за углом.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(400, 200);

        var search = new TextBox { Name = "search", Location = new Point(12, 12), Width = 376,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        var save = new Button { Name = "save", Location = new Point(313, 165), Size = new Size(75, 23),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
        var help = new Button { Name = "help", Location = new Point(12, 165), Size = new Size(75, 23) };
        Controls.AddRange(search, save, help);

        Shown += (_, _) =>
        {
            Report("400x200");
            ClientSize = new Size(600, 300);
            Report("600x300");
        };

        void Report(string title) =>
            Console.WriteLine($"{title}: " + string.Join("  ", new Control[] { search, save, help }
                .Select(c => $"{c.Name}=({c.Left},{c.Top},{c.Width}x{c.Height})")));
    }
}
```

```text
400x200: search=(12,12,376x27)  save=(313,165,75x23)  help=(12,165,75x23)
600x300: search=(12,12,576x27)  save=(513,265,75x23)  help=(12,165,75x23)
```

- Поле поиска с `Left | Right` стало шире на те же 200 пикселей, что и окно.
- Кнопка `save` с `Bottom | Right` переехала вслед за правым нижним углом, не меняя размера.
- У `help` остался якорь по умолчанию, и он не сдвинулся: при высоте 300 он уже не внизу.

## Dock

`Dock` прижимает элемент к краю контейнера во всю длину этого края, а `Fill` занимает то, что осталось. Порядок добавления важен: WinForms стыкует элементы с **конца** коллекции `Controls`, поэтому элемент с `Fill` добавляют первым.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(400, 200);

        Show(fillFirst: true);
        Show(fillFirst: false);

        void Show(bool fillFirst)
        {
            var panel = new Panel { Size = new Size(400, 200) };
            var list = new Panel { Name = "list", Dock = DockStyle.Fill };
            var toolbar = new Panel { Name = "toolbar", Dock = DockStyle.Top, Height = 30 };
            var status = new Panel { Name = "status", Dock = DockStyle.Bottom, Height = 20 };
            panel.Controls.AddRange(fillFirst ? [list, toolbar, status] : [toolbar, status, list]);
            panel.PerformLayout();

            Console.WriteLine($"added: {string.Join(", ", panel.Controls.Cast<Control>().Select(c => c.Name))}");
            foreach (Control c in new[] { toolbar, list, status })
                Console.WriteLine($"  {c.Name,-8} top={c.Top,-3} height={c.Height}");
            panel.Dispose();
        }
    }
}
```

```text
added: list, toolbar, status
  toolbar  top=0   height=30
  list     top=30  height=150
  status   top=180 height=20
added: toolbar, status, list
  toolbar  top=0   height=30
  list     top=0   height=200
  status   top=180 height=20
```

В первом случае панель инструментов и строка состояния заняли свои полосы, а список получил середину (150 пикселей). Во втором список добавлен последним, пристыкован первым и занял всю высоту — панели легли поверх него.

## TableLayoutPanel

**`TableLayoutPanel`** раскладывает элементы по строкам и столбцам. У каждой строки и столбца — стиль размера: `AutoSize` (по содержимому), `Absolute` (пиксели), `Percent` (доля оставшегося). Это основной инструмент для форм «подпись — поле».

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(400, 200);

        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var customer = new TextBox { Dock = DockStyle.Fill };
        var comment = new TextBox { Dock = DockStyle.Fill, Multiline = true };
        table.Controls.Add(new Label { Text = "Customer", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        table.Controls.Add(customer, 1, 0);
        table.Controls.Add(new Label { Text = "Comment", AutoSize = true }, 0, 2);
        table.Controls.Add(comment, 1, 2);
        Controls.Add(table);

        Shown += (_, _) =>
        {
            Report("400x200");
            ClientSize = new Size(600, 300);
            Report("600x300");
        };

        void Report(string title) => Console.WriteLine(
            $"{title}: customer width={customer.Width}, comment={comment.Width}x{comment.Height}, " +
            $"first column={table.GetColumnWidths()[0]}");
    }
}
```

```text
400x200: customer width=314, comment=314x161, first column=80
600x300: customer width=514, comment=514x261, first column=80
```

- Первый столбец подогнан под самую длинную подпись и не менялся.
- Второй столбец и третья строка получили всё остальное: при росте окна на 200×100 поля выросли ровно на столько же.
- Подписи не нужно двигать и пересчитывать: таблица делает это сама.

## FlowLayoutPanel

**`FlowLayoutPanel`** ставит элементы один за другим и переносит на новую строку, когда место кончается — как слова в абзаце.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(400, 200);

        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill };
        for (var i = 1; i <= 4; i++)
            flow.Controls.Add(new Button { Text = $"Tag {i}", Width = 90, Margin = new Padding(3) });
        Controls.Add(flow);

        Shown += (_, _) =>
        {
            Report("width 400");
            ClientSize = new Size(200, 200);
            Report("width 200");
        };

        void Report(string title) => Console.WriteLine(
            $"{title}: " + string.Join(" ", flow.Controls.Cast<Control>().Select(c => $"({c.Left},{c.Top})")));
    }
}
```

```text
width 400: (3,3) (99,3) (195,3) (291,3)
width 200: (3,3) (99,3) (3,32) (99,32)
```

При ширине 200 в строку помещаются две кнопки, остальные перенеслись ниже.

## Масштаб экрана

На многих экранах Windows увеличивает всё: 125%, 150%, 200%. Плотность измеряют в **DPI** (точек на дюйм): 96 DPI — это 100%. Координаты в коде — пиксели, и чтобы форма масштабировалась, WinForms должен знать, для какого DPI они написаны.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        SuspendLayout();
        // Coordinates below are written for 96 DPI (100% scale)
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Order desk";
        ClientSize = new Size(400, 200);
        var save = new Button { Location = new Point(313, 165), Size = new Size(75, 23), Text = "Save" };
        Controls.Add(save);
        ResumeLayout(false);

        Shown += (_, _) =>
        {
            Console.WriteLine($"DeviceDpi={DeviceDpi}, scale={DeviceDpi / 96.0:P0}, mode={Application.HighDpiMode}");
            Console.WriteLine($"ClientSize={ClientSize.Width}x{ClientSize.Height}");
            Console.WriteLine($"save: ({save.Left},{save.Top}) {save.Width}x{save.Height}");
        };
    }
}
```

```text
DeviceDpi=120, scale=125%, mode=SystemAware
ClientSize=500x250
save: (391,206) 94x29
```

Пример запускался на экране с масштабом 125%: заданные 400×200 превратились в 500×250, а кнопка переехала и выросла. Важен порядок: `SuspendLayout` в начале, `AutoScaleDimensions` и `AutoScaleMode`, затем элементы и `ResumeLayout`. Дизайнер пишет это в `Designer.cs` сам; в формах, собранных кодом вручную без этих строк, размеры не пересчитываются.

## Когда использовать

- **Координаты и `Anchor`** — небольшой диалог с постоянным набором элементов.
- **`Dock`** — каркас главного окна.
- **`TableLayoutPanel`** — форма ввода, особенно с переводом на другие языки, где длина подписей меняется.
- **`FlowLayoutPanel`** — набор однотипных элементов неизвестного числа.

Глубоко вложенные таблицы и потоки медленно считаются и трудно правятся; обычно хватает двух-трёх уровней. В [WPF](../../../wpf/modules/03-layout/basics.ru.md) панели — единственный обычный способ компоновки, а единицы не зависят от DPI, поэтому эти заботы там меньше.

## Попробуйте сами

<details><summary>Задать <code>help</code> якорь <code>Bottom | Left</code>. Где окажется кнопка при 600×300?</summary>

В точке (12, 265): расстояние до нижнего края сохраняется.

</details>

<details><summary>Задать кнопке <code>Anchor = Left | Right</code> в ячейке таблицы. Что произойдёт?</summary>

Она растянется на ширину ячейки: в `TableLayoutPanel` якоря действуют относительно ячейки.

</details>

<details><summary>В примере с таблицей сделать обе колонки <code>Percent, 50</code>. Какой ширины будет первая при 400?</summary>

200: доли делят всю доступную ширину поровну, содержимое подписей на это не влияет.

</details>

## Ошибки новичка

- ❌ Пересчитывать координаты в обработчике `Resize` → ✅ `Anchor`, `Dock` или панель.
- ❌ Добавить элемент с `Fill` последним → ✅ первым (или вызвать `BringToFront`).
- ❌ Проверять форму только при 100% → ✅ проверить хотя бы на 150%.
- ❌ Фиксированная ширина подписей → ✅ `AutoSize`.

## Итоги

- `Anchor` сохраняет расстояния до краёв, `Dock` прижимает к краю.
- Стыковка идёт с конца `Controls`: `Fill` добавляют первым.
- `TableLayoutPanel` и `FlowLayoutPanel` считают положение сами.
- Масштабирование по DPI требует `AutoScaleDimensions` и `AutoScaleMode`.

**Дальше:** форма тянется, но заказов в ней по-прежнему несколько строк без колонок. Списки и поля ввода — [04 · Списки и ввод](../04-lists-and-input/basics.ru.md).

## Связанные материалы

- [WPF: компоновка](../../../wpf/modules/03-layout/basics.ru.md)

## Источники

- [Position and layout of controls](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/layout)
- [Automatic form scaling](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/forms/autoscale)
- [TableLayoutPanel](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.tablelayoutpanel)
