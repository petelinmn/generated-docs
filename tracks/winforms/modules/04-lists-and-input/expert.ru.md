---
title: "Списки и ввод: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 04-lists-and-input
part: 1
tags: [winforms, listview, treeview, combobox, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Списки и ввод: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как это устроено

`ListBox`, `ComboBox`, `ListView` и `TreeView` — обёртки над стандартными элементами Windows. Коллекция `Items` до создания дескриптора хранится в управляемой памяти, после — синхронизируется с нативным элементом сообщениями. Поэтому часть поведения (выделение, уведомления) появляется только у созданного элемента.

## Справочник

| `ListView` | Значения |
|---|---|
| `View` | `LargeIcon` (по умолчанию), `SmallIcon`, `List`, `Details`, `Tile` |
| `SelectionChanged` | `SelectedIndexChanged`, `ItemSelectionChanged`, `VirtualItemsSelectionRangeChanged` |
| `ColumnClick` | `e.Column` |
| `CheckBoxes` | `CheckedItems`, `ItemChecked` |
| `LabelEdit` | `AfterLabelEdit`, `e.CancelEdit` |

| `ComboBox` | Что делает |
|---|---|
| `DropDownStyle` | `DropDown`, `DropDownList`, `Simple` |
| `SelectionChangeCommitted` | выбор сделал пользователь, а не код |
| `AutoCompleteMode` | подсказки при вводе |
| `FormattingEnabled`, `FormatString` | формат отображения |

| Символ маски | Смысл |
|---|---|
| `0` | цифра, обязательна |
| `9` | цифра или пробел |
| `L`, `?` | буква обязательная, необязательная |
| `A`, `a` | буква или цифра |
| `\` | следующий символ как есть |

## Подвохи

1. `SelectedIndexChanged` у `ListView` приходит дважды при смене строки.
2. `ComboBox.SelectedIndexChanged` срабатывает и от кода; для действий пользователя есть `SelectionChangeCommitted`.
3. Один `ListViewItem` или `TreeNode` нельзя добавить в два элемента: нужен `Clone()`.
4. `MaskedTextBox` не отклоняет неполный ввод сам.
5. `Sorted = true` у `ListBox` сортирует по отображаемому тексту и меняет индексы.
6. `ListView.SelectedItems` в виртуальном режиме бросает `InvalidOperationException`.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| `ListView` | прост, значки и группы | нет редактирования ячеек и привязки данных |
| `DataGridView` | редактирование, привязка | сложнее, тяжелее |
| виртуальный режим | быстрый при больших объёмах | выделение, сортировка и поиск — своими силами |

## Чек-лист code review

- Данные берутся из `Tag`/`SelectedItem`, не из текста.
- Перед `SelectedItems[0]` проверяется `Count`.
- Массовое заполнение обёрнуто в `BeginUpdate`/`EndUpdate`.
- Сортировка сравнивает значения.
- `TabIndex` задан и идёт в порядке ввода.

## Вопросы с собеседований

**1. Чем `ListView` отличается от `ListBox`?**

<details><summary>Ответ</summary>

Колонки, значки, группы; элементы — `ListViewItem`, а не любые объекты.

</details>

**2. Есть ли у `ListView` привязка `DataSource`?**

<details><summary>Ответ</summary>

Нет, строки заполняют кодом.

</details>

**3. Где хранить объект, соответствующий строке?**

<details><summary>Ответ</summary>

В `Tag`.

</details>

**4. Подвох: почему обработчик выделения падает с `ArgumentOutOfRangeException`?**

<details><summary>Ответ</summary>

Событие пришло в момент снятия выделения, а `SelectedItems` пуст.

</details>

**5. Как отсортировать числовую колонку?**

<details><summary>Ответ</summary>

Свой `IComparer` в `ListViewItemSorter`.

</details>

**6. Зачем `BeginUpdate`?**

<details><summary>Ответ</summary>

Чтобы элемент не перерисовывался после каждой добавленной строки.

</details>

**7. Что такое виртуальный режим?**

<details><summary>Ответ</summary>

Элемент хранит только число строк и запрашивает видимые событием.

</details>

**8. Как отличить выбор пользователя в `ComboBox` от выбора из кода?**

<details><summary>Ответ</summary>

`SelectionChangeCommitted`.

</details>

**9. Что определяет порядок обхода по Tab?**

<details><summary>Ответ</summary>

`TabIndex` внутри контейнера и `TabStop`.

</details>

**10. Подвох: куда уйдёт фокус по Alt + букве из `Label`?**

<details><summary>Ответ</summary>

На следующий за надписью по `TabIndex` элемент.

</details>

## Шпаргалка

```text
ListView: View=Details, Columns.Add, Items.Add(new ListViewItem([..]) { Tag = x })
TreeView: Nodes.Add("a").Nodes.Add("b"), AfterSelect -> e.Node
ComboBox: DisplayMember, ValueMember, SelectedItem, DropDownList
keyboard: TabIndex, TabStop, "&Name"
```

## Связанные материалы

- [02 · Элементы и события](../02-controls-and-events/expert.ru.md)

## Источники

- [ComboBox.SelectionChangeCommitted](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.combobox.selectionchangecommitted)
- [MaskedTextBox.Mask](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.maskedtextbox.mask)
