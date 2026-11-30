---
title: "Квиз: пагинация"
lang: ru
track: postgresql
kind: recipe
doc: quiz
slug: pagination
part: 2
tags: [pagination,keyset-pagination,indexes]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Квиз: пагинация

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [production](advanced.ru.md) · 🔴 [масштаб](expert.ru.md).

## 1. 🟢 Что служит курсором keyset-пагинации?

- A) Номер страницы
- B) Значения ключа сортировки последней строки
- C) `OFFSET`
- D) PID сессии

<details><summary>Ответ</summary>

**B.** → [Минимальное решение](basics.ru.md)

</details>

## 2. 🟢 Зачем `id` в `ORDER BY created_at DESC, id DESC`?

- A) Красота
- B) Полный порядок при равных `created_at`
- C) Ускоряет `count`
- D) Не нужен

<details><summary>Ответ</summary>

**B.** → [Минимальное решение](basics.ru.md)

</details>

## 3. 🟡 `OFFSET 50000 LIMIT 20` читает из индекса

- A) 20 строк
- B) 50020 строк
- C) 0
- D) 50000 страниц

<details><summary>Ответ</summary>

**B.** → [Production](advanced.ru.md)

</details>

## 4. 🟡 Вставка новой записи в начало при `OFFSET`-пагинации приводит к

- A) Повтору строки на следующей странице
- B) Ошибке
- C) Ничему
- D) Удалению

<details><summary>Ответ</summary>

**A.** → [Production](advanced.ru.md)

</details>

## 5. 🟡 Как узнать, есть ли следующая страница?

- A) `count(*)` обязательно
- B) Запросить `limit + 1`
- C) `OFFSET 1`
- D) Никак

<details><summary>Ответ</summary>

**B.** → [Production](advanced.ru.md)

</details>

## 6. 🔴 Найдите проблему: `WHERE a < x OR (a = x AND id < y)`

<details><summary>Ответ</summary>

Результат верный, но условие становится фильтром, а не границей индекса. Используйте `(a, id) < (x, y)`. → [Масштаб](expert.ru.md)

</details>

## 7. 🔴 Что произойдёт со строками, где ключ сортировки `NULL`?

- A) Идут первыми всегда
- B) Выпадают из условия сравнения
- C) Ошибка
- D) Дублируются

<details><summary>Ответ</summary>

**B.** → [Масштаб](expert.ru.md)

</details>
