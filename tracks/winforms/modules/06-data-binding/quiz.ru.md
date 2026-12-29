---
title: "Квиз: Привязка данных"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 06-data-binding
part: 1
tags: [winforms, data-binding, bindingsource, bindinglist, inotifypropertychanged]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Привязка данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает `DataBindings.Add("Text", order, "Customer")`?

<details><summary>Ответ</summary>

Связывает `Text` элемента со свойством `Customer`. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какой список сообщает о добавлении?

- A) `List<T>`
- B) `BindingList<T>`
- C) `Array`

<details><summary>Ответ</summary>

**B.** Остальные не уведомляют. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Какой интерфейс сообщает о смене свойства?

<details><summary>Ответ</summary>

`INotifyPropertyChanged`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что хранит `BindingSource` кроме данных?

<details><summary>Ответ</summary>

Текущую позицию. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Режим обновления по умолчанию?

<details><summary>Ответ</summary>

`OnValidation`. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Объект без уведомлений изменён из кода. Что в поле?

<details><summary>Ответ</summary>

Старое значение. → [Базовая](basics.ru.md)

</details>

## 7. 🟡 Какое событие превращает число в строку с валютой?

<details><summary>Ответ</summary>

`Format`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как получить строки текущего клиента во втором списке?

<details><summary>Ответ</summary>

`new BindingSource(customers, "Lines")`. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что будет после неразобранного ввода при попытке закрыть форму?

<details><summary>Ответ</summary>

Форма не закроется, пока значение не исправят или не вернут. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Фильтрует ли `BindingSource.Filter` `BindingList<T>`?

<details><summary>Ответ</summary>

Нет: `SupportsFiltering` равно `False`. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что нужно для отмены правки строки?

<details><summary>Ответ</summary>

`IEditableObject`. → [Экспертная](expert.ru.md)

</details>
