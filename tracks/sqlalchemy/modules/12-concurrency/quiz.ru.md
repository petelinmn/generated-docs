---
title: "Квиз: 12 · Конкурентность"
lang: ru
track: sqlalchemy
kind: module
doc: quiz
slug: 12-concurrency
part: 3
tags: [sqlalchemy, concurrency, locking, isolation-levels, optimistic-locking, transactions]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 12 · Конкурентность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая строка безопасна при двух одновременных продажах?

- A) `stock.count = stock.count - 1`
- B) `update(Stock).values(count=Stock.count - 1)`
- C) `stock.count -= 1` внутри `session.begin()`
- D) все безопасны

<details>
<summary>Ответ</summary>


**B.** Вычитает сама база. A и C записывают число, посчитанное по старому чтению. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что делает второй вызов с `with_for_update=True`?

<details>
<summary>Ответ</summary>


Ждёт конца первой транзакции и читает новое значение. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что означает `StaleDataError`?

<details>
<summary>Ответ</summary>


Строку изменили после того, как мы её прочитали. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Форму правят десять минут. Какая защита?

<details>
<summary>Ответ</summary>


Номер версии: блокировку держать нельзя. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Спасает ли `CHECK (count >= 0)` от потерянного обновления?

<details>
<summary>Ответ</summary>


Нет: оба пишут допустимое число. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему блокировка строки не помогла с правилом «не меньше пяти»?

<details>
<summary>Ответ</summary>


Продавцы меняют разные строки. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему повторяют всю транзакцию?

<details>
<summary>Ответ</summary>


Решение принято по устаревшему чтению. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что вернёт задание в очередь, если работник упал?

<details>
<summary>Ответ</summary>


Откат его транзакции. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Две функции блокируют одни строки в разном порядке. Чем это кончится?

<details>
<summary>Ответ</summary>


Взаимной блокировкой; сортируйте строки. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Чем опасна `pg_try_advisory_lock` без `xact` в пуле?

<details>
<summary>Ответ</summary>


Она живёт до закрытия соединения, а пул его не закрывает. → [Экспертная теория](expert.ru.md)


</details>
