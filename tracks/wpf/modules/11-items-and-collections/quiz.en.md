---
title: "Quiz: Items and collections"
lang: en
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

# Quiz: Items and collections

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where do sorting and filtering live?

- A) `ObservableCollection`
- B) `ICollectionView`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Does the collection order change after `SortDescriptions`?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 3. 🟢 How do you get the default view?

<details><summary>Answer</summary>

`CollectionViewSource.GetDefaultView`. → [Basics](basics.en.md)

</details>

## 4. 🟢 A filtered property of an order changed. What do you do?

<details><summary>Answer</summary>

`view.Refresh()` or live filtering. → [Basics](basics.en.md)

</details>

## 5. 🟢 Which class is the basis of `ListBox` and `DataGrid`?

<details><summary>Answer</summary>

`ItemsControl`. → [Basics](basics.en.md)

</details>

## 6. 🟡 What turns virtualization off?

- A) a `ListBox` inside a `ScrollViewer`
- B) `DisplayMemberPath`

<details><summary>Answer</summary>

**A.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Adding from `Task.Run` to a bound collection. What happens?

<details><summary>Answer</summary>

`NotSupportedException` without synchronization. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you change a list's panel?

<details><summary>Answer</summary>

`ItemsPanel` with an `ItemsPanelTemplate`. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 How do you set a margin on containers?

<details><summary>Answer</summary>

`ItemContainerStyle`. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Two lists over one collection, one is filtered. How do you separate them?

<details><summary>Answer</summary>

Separate `CollectionViewSource` objects or `new ListCollectionView`. → [Expert](expert.en.md)

</details>

## 11. 🔴 Why is `CustomSort` better than `SortDescriptions`?

<details><summary>Key points of a good answer</summary>

- no reflection;
- any comparison logic.

</details>
