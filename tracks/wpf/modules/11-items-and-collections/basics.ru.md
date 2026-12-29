---
title: "Списки и коллекции: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 11-items-and-collections
part: 2
tags: [wpf, items-control, collection-view, virtualization]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Списки и коллекции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · Привязка данных](../05-data-binding/basics.ru.md), [10 · Шаблоны](../10-templates/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Оператор **OrderDesk** хочет видеть заказы по алфавиту, скрывать мелкие и группировать по городам, не теряя исходный список. Для этого между коллекцией и списком в WPF стоит **представление коллекции** (collection view).

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## ItemsControl

`ItemsControl` — базовый элемент «показать много объектов». От него наследуются `ListBox`, `ListView`, `ComboBox`, `TreeView`, `DataGrid`. Объекты берутся из `ItemsSource`, вид строки задаёт [`ItemTemplate`](../10-templates/basics.ru.md) или `DisplayMemberPath`.

## Представление коллекции

Список привязывается не к самой коллекции, а к `ICollectionView` поверх неё. Представление хранит порядок, фильтр, группы и текущий элемент; данные остаются нетронутыми. Как «вид» таблицы в базе данных.

```mermaid
flowchart LR
    C["ObservableCollection&lt;Order&gt;"] --> V["ICollectionView<br>sort · filter · group"] --> L["ListBox"]
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <ListBox x:Name="List" DisplayMemberPath="Customer" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;

namespace OrderDesk;

public record Order(string Customer, decimal Total, string City);

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var orders = new ObservableCollection<Order>
        {
            new("Vera", 300m, "Kazan"), new("Anna", 1200m, "Moscow"),
            new("Boris", 75m, "Kazan"), new("Gleb", 500m, "Moscow"),
        };
        var view = CollectionViewSource.GetDefaultView(orders);
        List.ItemsSource = orders;
        Show("source", view);
        view.SortDescriptions.Add(new SortDescription(nameof(Order.Customer), ListSortDirection.Ascending));
        Show("sorted", view);
        view.Filter = o => ((Order)o).Total >= 100;
        Show("filtered", view);
        orders.Add(new Order("Boris Jr", 900m, "Kazan"));
        Show("added", view);
        Console.WriteLine($"collection order: {string.Join(", ", orders.Select(o => o.Customer))}");
        view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(Order.City)));
        foreach (CollectionViewGroup group in view.Groups)
            Console.WriteLine($"group {group.Name}: {group.ItemCount}");
    }

    private void Show(string step, ICollectionView view) =>
        Console.WriteLine($"{step,-8} {string.Join(", ", view.Cast<Order>().Select(o => o.Customer))}" +
                          $"  (list: {List.Items.Count})");
}
```

```text
source   Vera, Anna, Boris, Gleb  (list: 4)
sorted   Anna, Boris, Gleb, Vera  (list: 4)
filtered Anna, Gleb, Vera  (list: 3)
added    Anna, Boris Jr, Gleb, Vera  (list: 4)
collection order: Vera, Anna, Boris, Gleb, Boris Jr
group Moscow: 2
group Kazan: 2
```

- `GetDefaultView` возвращает то же представление, которым уже пользуется список: в `ItemsSource` отдана коллекция, а сортировка всё равно применилась.
- Добавленный `Boris Jr` сразу встал на своё место и прошёл фильтр.
- Порядок самой коллекции не изменился.
- Группы перечислены в порядке первого появления после сортировки: первой идёт `Moscow` с `Anna`.

Чтобы группы были видны на экране, списку задают `GroupStyle`; свойство `view.Groups` есть и без него.

## Когда использовать

| Задача | Лучше |
|---|---|
| сортировка и фильтр готового списка на экране | `ICollectionView` |
| выборка из базы на миллионы строк | запрос на стороне сервера ([EF Core](../../../entity-framework-core/overview.ru.md)) |
| таблица с колонками и редактированием | `DataGrid` |

Переприсваивать новую отфильтрованную коллекцию можно, но тогда теряются выделение и прокрутка.

## Попробуйте сами

<details><summary>Изменить фильтр на <code>Total &gt;= 500</code>. Что выведет шаг <code>filtered</code>?</summary>

`Anna, Gleb`: у `Vera` сумма 300.

</details>

<details><summary>У заказа изменили <code>Total</code> так, что он не проходит фильтр. Пропадёт ли он сам?</summary>

Нет: фильтр не переоценивается при изменении свойств. Нужен `view.Refresh()` или live filtering (продвинутый уровень).

</details>

## Ошибки новичка

- ❌ Сортировать саму коллекцию перестановками → ✅ `SortDescriptions`.
- ❌ `List<T>` при добавлении строк → ✅ `ObservableCollection<T>`.
- ❌ Ждать пересчёта фильтра после изменения свойства → ✅ `Refresh()`.

## Итоги

- `ItemsControl` — основа всех списков.
- Сортировка, фильтр и группы живут в представлении, не в данных.
- У коллекции одно представление по умолчанию, общее для всех списков.

**Дальше:** оператор вводит сумму — как проверить ввод: [12 · Проверка ввода](../12-validation/basics.ru.md).

## Связанные материалы

- [Windows Forms: списки и ввод](../../../winforms/modules/04-lists-and-input/basics.ru.md)
- [05 · Привязка данных](../05-data-binding/advanced.ru.md)

## Источники

- [ItemsControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.itemscontrol)
- [CollectionView](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.collectionview)
