---
title: "Квиз: QuickGrid"
lang: ru
track: blazor
kind: library
doc: quiz
slug: quickgrid
part: 2
tags: [blazor, quickgrid, data-grid, pagination, sorting, virtualization]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# Квиз: QuickGrid

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Какой тип ожидает `Items`?

<details><summary>Ответ</summary>

`IQueryable<T>`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как включить сортировку колонки?

<details><summary>Ответ</summary>

`Sortable="true"`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что хранит `PaginationState`? A. Номер и размер страницы B. Данные C. Колонки

<details><summary>Ответ</summary>

A. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Есть ли редактирование ячеек?

<details><summary>Ответ</summary>

Нет. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что получает `ItemsProvider`?

<details><summary>Ответ</summary>

Начальный индекс, количество, сортировку и токен отмены. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как отсортировать шаблонную колонку по двум полям?

<details><summary>Ответ</summary>

`GridSort<T>.ByAscending(…).ThenAscending(…)` в `SortBy`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что верно? (несколько) A. Фильтр меняет запрос `Items`. B. `ColumnOptions` видны всегда. C. Токен отмены стоит передавать дальше.

<details><summary>Ответ</summary>

A и C. Панель открывается кнопкой. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Где хранится номер страницы в .NET 11 по умолчанию?

<details><summary>Ответ</summary>

В параметре URL. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Почему тест насчитал 10 строк вместо 7?

<details><summary>Ответ</summary>

Таблица дополняет страницу пустыми строками. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что нужно для двух таблиц на странице?

<details><summary>Ответ</summary>

Разные `QueryParameterNameOptions`. → [Экспертная теория](expert.ru.md)

</details>
