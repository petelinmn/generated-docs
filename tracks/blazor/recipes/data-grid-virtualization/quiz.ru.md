---
title: "Квиз: большая таблица"
lang: ru
track: blazor
kind: recipe
doc: quiz
slug: data-grid-virtualization
part: 3
tags: [blazor, virtualization, quickgrid, server-paging, debounce, keyset-pagination]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# Квиз: большая таблица

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Что получает поставщик `Virtualize`?

<details><summary>Ответ</summary>

Начальный индекс, количество и токен отмены. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что он должен вернуть?

<details><summary>Ответ</summary>

Порцию и общее число. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Почему запрошены все строки?

<details><summary>Ответ</summary>

У контейнера нет высоты и прокрутки. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что рисует виртуализация? A. Всё B. Видимое и запас C. Только первую страницу

<details><summary>Ответ</summary>

B. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как перечитать данные после смены поиска?

<details><summary>Ответ</summary>

`grid.RefreshDataAsync()`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Зачем `ThenBy(p => p.Id)`?

<details><summary>Ответ</summary>

Устойчивый порядок при равных значениях. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что верно? (несколько) A. Debounce уменьшает число запросов. B. Токен отмены не нужен. C. `TimeProvider` помогает тестировать задержку.

<details><summary>Ответ</summary>

A и C. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Почему прокрутка в конец таблицы в SQL медленнее?

<details><summary>Ответ</summary>

Большой `OFFSET`. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Может ли seek-пагинация заменить ползунок прокрутки?

<details><summary>Ответ</summary>

Нет: она не прыгает на произвольную позицию. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем опасен кеш на `Dictionary` в singleton?

<details><summary>Ответ</summary>

Не потокобезопасен и растёт без ограничения. → [Экспертная теория](expert.ru.md)

</details>
