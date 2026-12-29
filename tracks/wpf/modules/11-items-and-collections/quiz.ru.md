---
title: "Квиз: Списки и коллекции"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 11-items-and-collections
part: 2
tags: [wpf, items-control, collection-view, virtualization]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Списки и коллекции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где хранятся сортировка и фильтр?

- A) `ObservableCollection`
- B) `ICollectionView`

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Изменится ли порядок коллекции после `SortDescriptions`?

<details><summary>Ответ</summary>

Нет. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как получить представление по умолчанию?

<details><summary>Ответ</summary>

`CollectionViewSource.GetDefaultView`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 У заказа изменилось свойство фильтра. Что сделать?

<details><summary>Ответ</summary>

`view.Refresh()` или live filtering. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Какой класс — основа `ListBox` и `DataGrid`?

<details><summary>Ответ</summary>

`ItemsControl`. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что отключит виртуализацию?

- A) `ListBox` внутри `ScrollViewer`
- B) `DisplayMemberPath`

<details><summary>Ответ</summary>

**A.** → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Добавление из `Task.Run` в привязанную коллекцию. Что будет?

<details><summary>Ответ</summary>

`NotSupportedException` без синхронизации. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как сменить панель списка?

<details><summary>Ответ</summary>

`ItemsPanel` с `ItemsPanelTemplate`. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Как задать отступ контейнерам?

<details><summary>Ответ</summary>

`ItemContainerStyle`. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Два списка одной коллекции, один фильтруется. Как разделить?

<details><summary>Ответ</summary>

Отдельные `CollectionViewSource` или `new ListCollectionView`. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Чем `CustomSort` лучше `SortDescriptions`?

<details><summary>Ключевые пункты ответа</summary>

- не использует отражение;
- любая логика сравнения.

</details>
