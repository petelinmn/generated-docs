---
title: "Квиз: 11 · Производительность ORM"
lang: ru
track: django
kind: module
doc: quiz
slug: 11-orm-performance
part: 3
tags: [django, orm, performance, database-indexes, n-plus-one, transactions]
versions: "Django 6.1, PostgreSQL 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 11 · Производительность ORM

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько запросов сделает цикл по 20 заказам с `FETCH_PEERS`, читающий покупателя?

- A) 1
- B) 2
- C) 20
- D) 21

<details>
<summary>Ответ</summary>


**B.** Заказы и сразу все покупатели; 21 — без режима. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему сумму считают в базе?

<details>
<summary>Ответ</summary>


Не нужно перевозить строки и создавать объекты. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что делает `FETCH_RAISE`?

<details>
<summary>Ответ</summary>


Бросает исключение вместо скрытого запроса. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чем проверить, есть ли хотя бы одна строка?

<details>
<summary>Ответ</summary>


`exists()`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что вернёт `values_list("name", flat=True)`?

<details>
<summary>Ответ</summary>


Имена без создания объектов моделей. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Чем полезен частичный индекс для новых заказов?

<details>
<summary>Ответ</summary>


Он мал и уже отсортирован: база берёт первые строки без сортировки. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему далёкая страница с `OFFSET` медленная?

<details>
<summary>Ответ</summary>


База читает и отбрасывает все предыдущие строки. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Два потока прочитали 1000 и прибавили по 100 через `save()`. Итог?

<details>
<summary>Ответ</summary>


1100: одно изменение потеряно. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Чем `iterator()` отличается от `all()`?

<details>
<summary>Ответ</summary>


Не хранит объекты в кэше QuerySet и читает порциями. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Чем опасен вызов платёжного сервиса внутри `atomic`?

<details>
<summary>Ответ</summary>


Блокировки держатся, пока отвечает сеть. → [Экспертная теория](expert.ru.md)


</details>
