---
title: "Lists and input: advanced"
lang: en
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

# Lists and input: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Sorting and batch filling

`ListView.Sorting` compares the text of the first column. To sort numbers and dates, set `ListViewItemSorter` — an `IComparer` that compares the data itself. `BeginUpdate` and `EndUpdate` switch redrawing off during bulk filling.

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

- By text `100` comes before `25` and `9`: characters are compared.
- Changing the selection raised the event twice: first the old one was removed (`count=0`), then the new one set. A handler reading `SelectedItems[0]` must check `Count`.

## Virtual mode

A hundred thousand `ListViewItem`s take memory and time to add. In virtual mode the control is told only the row count and asks for the visible ones through `RetrieveVirtualItem`.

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

Only rows near the visible area are created. Read the selection through `SelectedIndices` and the data from your own list by index. Properties that walk all rows (`SelectedItems`, `CheckedItems`) are unavailable in this mode, and so is built-in sorting: sort the source.

## Best practices

- `BeginUpdate`/`EndUpdate` when adding many rows to `ListBox`, `ComboBox`, `ListView`, `TreeView`; put `EndUpdate` in `finally`.
- Load heavy tree branches in `BeforeExpand`, with a placeholder node.
- Take the chosen object from `Tag` or `SelectedItem`, not from `Text`.
- Fit column widths after filling: `AutoResizeColumns`.

## Common mistakes

- ❌ `SelectedItems[0]` without checking `Count`.
- ❌ A numeric column sorted as text.
- ❌ Thousands of tree nodes created when the form opens.

## Comparison with other tracks

In WPF list virtualization is done by the panel and rows are described by a data template. In WinForms virtual mode is written by hand through an event.

## Related materials

- [16 · Performance and resources](../16-performance-and-resources/basics.en.md)

## Sources

- [ListView.ListViewItemSorter](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.listview.listviewitemsorter)
- [ListView.VirtualMode](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.listview.virtualmode)
