---
title: "Списки и коллекции: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 11-items-and-collections
part: 2
tags: [wpf, items-control, collection-view, virtualization]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Списки и коллекции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Генератор контейнеров

`ItemContainerGenerator` связывает объекты и контейнеры: `ContainerFromItem`, `ContainerFromIndex`, `ItemFromContainer`. Контейнеры появляются при компоновке, поэтому в конструкторе их нет; `StatusChanged` сообщает о готовности, `ScrollIntoView` заставляет создать нужный. Если объект сам является элементом нужного типа (`ListBoxItem` в `ListBox`), он и служит контейнером.

## Справочник

| Свойство | Назначение |
|---|---|
| `ItemsSource` / `Items` | the data; only one of the two can be used |
| `ItemTemplate`, `ItemTemplateSelector`, `DisplayMemberPath` | row look |
| `ItemsPanel` | layout of containers |
| `ItemContainerStyle` | style of containers |
| `GroupStyle` | group headers |
| `IsSynchronizedWithCurrentItem` | selection follows the view's current item |
| `SelectedItem`, `SelectedValue` + `SelectedValuePath` | selection |
| `VirtualizingPanel.ScrollUnit` | scroll by item or pixel |
| `AlternationCount` | striped rows |

Представление зависит от источника: для `IList` это `ListCollectionView`, для просто `IEnumerable` — внутренняя обёртка. `ListCollectionView.CustomSort` с `IComparer` заметно быстрее `SortDescriptions`, которые читают свойства через отражение.

## Подвохи

1. Два списка одной коллекции делят представление по умолчанию: фильтр одного виден в другом.
2. Фильтр не реагирует на изменение свойств.
3. `Items.Add` после задания `ItemsSource` бросает исключение.
4. `ContainerFromIndex` для невидимой строки возвращает `null`.
5. Группировка без `VirtualizingPanel.IsVirtualizingWhenGrouping="True"` отключает виртуализацию.
6. Изменение коллекции во время перечисления или из фона — исключение.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| `Standard` virtualization | simple row state | allocations while scrolling |
| `Recycling` | fewer allocations | state in controls leaks between rows |
| `DataGrid` | columns, editing, sorting | heavier than `ListBox` |

## Чек-лист code review

- Виртуализация на длинных списках сохранена.
- Нет списков внутри `ScrollViewer`.
- Изменения коллекции идут в UI-потоке или синхронизированы.
- Общее представление по умолчанию используется осознанно.
- Шаблон строки лёгкий.
- Состояние строки хранится в модели.

## Вопросы с собеседований

**1. Что такое `ICollectionView`?**

<details><summary>Ответ</summary>

Слой над коллекцией: сортировка, фильтр, группы, текущий элемент.

</details>

**2. Изменяет ли сортировка исходную коллекцию?**

<details><summary>Ответ</summary>

Нет.

</details>

**3. Зачем `ObservableCollection`?**

<details><summary>Ответ</summary>

Уведомляет список о добавлении и удалении.

</details>

**4. Что такое виртуализация UI?**

<details><summary>Ответ</summary>

Контейнеры только для видимых строк.

</details>

**5. Что её ломает?**

<details><summary>Ответ</summary>

Бесконечная высота, своя панель, группировка без настройки.

</details>

**6. `ItemsControl` и `ListBox`?**

<details><summary>Ответ</summary>

`ListBox` добавляет выделение, прокрутку и виртуализацию.

</details>

**7. Подвох: отфильтровали один список, изменился и второй. Почему?**

<details><summary>Ответ</summary>

Общее представление по умолчанию.

</details>

**8. Как добавлять из фонового потока?**

<details><summary>Ответ</summary>

Через `Dispatcher` или `EnableCollectionSynchronization`.

</details>

**9. Что такое контейнер элемента?**

<details><summary>Ответ</summary>

Обёртка вокруг объекта в списке.

</details>

**10. Подвох: почему `ContainerFromItem` вернул `null`?**

<details><summary>Ответ</summary>

Строка не создана: ещё не было компоновки или она вне экрана.

</details>

## Шпаргалка

```text
view = CollectionViewSource.GetDefaultView(source)
view.SortDescriptions / Filter / GroupDescriptions / Refresh / DeferRefresh
VirtualizingPanel.VirtualizationMode="Recycling"
```

## Связанные материалы

- [17 · Производительность: экспертная](../17-performance/expert.ru.md)

## Источники

- [ItemContainerGenerator](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.itemcontainergenerator)
- [ListCollectionView](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.listcollectionview)
