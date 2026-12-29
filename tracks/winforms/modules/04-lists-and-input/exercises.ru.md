---
title: "Упражнения: Списки и ввод"
lang: ru
track: winforms
kind: module
doc: exercises
slug: 04-lists-and-input
part: 1
tags: [winforms, listview, treeview, combobox, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Списки и ввод

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Таблица заказов

**Задача:** `ListView` с колонками клиента, города и суммы и дерево категорий; выведите выбранную категорию и строку.

**Ожидаемый результат:**

```text
category: Books\Science, level 1
row: Boris | Moscow | 80.00
tag type: Order
rows: 2, root nodes: 2, all nodes: 4
```

<details><summary>Подсказка</summary>

`View.Details`, `Tag`, `AfterSelect`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Сортировка по значению

**Задача:** отсортировать суммы как числа и посчитать события выделения.

**Ожидаемый результат:**

```text
by text:  100, 25, 9
by value: 9, 25, 100
select first
  SelectedIndexChanged, count=1
select second
  SelectedIndexChanged, count=0
  SelectedIndexChanged, count=1
```

<details><summary>Подсказка</summary>

`ListViewItemSorter`, `IComparer`.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. 🔴 Сто тысяч строк

**Задача:** показать 100 000 заказов, не создавая их все.

**Ожидаемый результат:**

```text
size: 100000
items created after showing: under 100 = True
items created after scrolling: under 200 = True
selected index: 50000
SelectedItems in virtual mode: InvalidOperationException
```

<details><summary>Подсказка</summary>

`VirtualMode`, `VirtualListSize`, `RetrieveVirtualItem`.

</details>

<details><summary>Решение</summary>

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

</details>
