---
title: "Списки и ввод: продвинутая теория"
lang: ru
track: winforms
kind: module
doc: advanced
slug: 04-lists-and-input
part: 1
tags: [winforms, listview, treeview, combobox, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Списки и ввод: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Сортировка и пакетное заполнение

`ListView.Sorting` сравнивает тексты первой колонки. Чтобы сортировать числа и даты, задают `ListViewItemSorter` — объект `IComparer`, сравнивающий сами данные. `BeginUpdate` и `EndUpdate` отключают перерисовку на время массового заполнения.

`MainForm.cs`:

```csharp
using System.Collections;

namespace OrderDesk;

public class MainForm : Form
{
    private sealed class TotalComparer : IComparer
    {
        public int Compare(object? x, object? y) =>
            ((decimal)((ListViewItem)x!).Tag!).CompareTo((decimal)((ListViewItem)y!).Tag!);
    }

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(300, 200);
        var list = new ListView { Dock = DockStyle.Fill, View = View.Details };
        list.Columns.Add("Total", 120);
        Controls.Add(list);

        Shown += (_, _) =>
        {
            list.BeginUpdate();
            foreach (var total in new[] { 100m, 9m, 25m })
                list.Items.Add(new ListViewItem($"{total}") { Tag = total });
            list.EndUpdate();

            list.Sorting = SortOrder.Ascending;
            Console.WriteLine("by text:  " + Texts(list));
            list.ListViewItemSorter = new TotalComparer();
            Console.WriteLine("by value: " + Texts(list));

            list.SelectedIndexChanged += (_, _) => Console.WriteLine($"  SelectedIndexChanged, count={list.SelectedIndices.Count}");
            list.MultiSelect = false;
            Console.WriteLine("select first");
            list.Items[0].Selected = true;
            Console.WriteLine("select second");
            list.Items[1].Selected = true;
        };
    }

    private static string Texts(ListView list) =>
        string.Join(", ", list.Items.Cast<ListViewItem>().Select(i => i.Text));
}
```

```text
by text:  100, 25, 9
by value: 9, 25, 100
select first
  SelectedIndexChanged, count=1
select second
  SelectedIndexChanged, count=0
  SelectedIndexChanged, count=1
```

- По тексту `100` идёт раньше `25` и `9`: сравниваются символы.
- При смене выделения событие пришло дважды: сначала сняли старое (`count=0`), потом поставили новое. Обработчик, читающий `SelectedItems[0]`, обязан проверять `Count`.

## Виртуальный режим

Сто тысяч `ListViewItem` занимают память и долго добавляются. В виртуальном режиме элементу сообщают только количество строк, а он запрашивает видимые через `RetrieveVirtualItem`.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private readonly ListView _list = new() { Dock = DockStyle.Fill, View = View.Details, VirtualMode = true };
    private int _requests;

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(300, 200);
        _list.Columns.Add("Order", 200);
        _list.RetrieveVirtualItem += (_, e) =>
        {
            _requests++;
            e.Item = new ListViewItem($"order {e.ItemIndex + 1}");
        };
        Controls.Add(_list);

        Shown += (_, _) =>
        {
            _list.VirtualListSize = 100_000;
            _list.Update();
            Console.WriteLine($"size: {_list.VirtualListSize}");
            Console.WriteLine($"items created after showing: under 100 = {_requests < 100}");
            _list.EnsureVisible(50_000);
            _list.Update();
            Console.WriteLine($"items created after scrolling: under 200 = {_requests < 200}");
            _list.SelectedIndices.Add(50_000);
            Console.WriteLine($"selected index: {_list.SelectedIndices[0]}");
            try
            {
                _ = _list.SelectedItems.Count;
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("SelectedItems in virtual mode: InvalidOperationException");
            }
        };
    }
}
```

```text
size: 100000
items created after showing: under 100 = True
items created after scrolling: under 200 = True
selected index: 50000
SelectedItems in virtual mode: InvalidOperationException
```

Создаются только строки возле видимой области. Выделение читают через `SelectedIndices`, данные — из своего списка по индексу. Свойства, перебирающие все строки (`SelectedItems`, `CheckedItems`), в этом режиме недоступны, встроенная сортировка тоже: сортируют источник.

## Лучшие практики

- `BeginUpdate`/`EndUpdate` при добавлении многих строк в `ListBox`, `ComboBox`, `ListView`, `TreeView`; `EndUpdate` — в `finally`.
- Узлы дерева с тяжёлым содержимым догружать в `BeforeExpand`, положив узел-заглушку.
- Выбранный объект брать из `Tag` или `SelectedItem`, а не из `Text`.
- Ширины колонок подгонять после заполнения: `AutoResizeColumns`.

## Частые ошибки

- ❌ `SelectedItems[0]` без проверки `Count`.
- ❌ Числовая колонка с текстовой сортировкой.
- ❌ Тысячи узлов дерева при открытии формы.

## Сравнение с другими треками

В WPF виртуализацию списков включает панель, а строки описывают шаблоном данных. В WinForms виртуальный режим пишут вручную через событие.

## Связанные материалы

- [16 · Производительность и ресурсы](../16-performance-and-resources/basics.ru.md)

## Источники

- [ListView.ListViewItemSorter](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.listview.listviewitemsorter)
- [ListView.VirtualMode](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.listview.virtualmode)
