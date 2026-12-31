---
title: "Квиз: 09 · Массовые операции и производительность"
lang: ru
track: go-databases
kind: module
doc: quiz
slug: 09-bulk-and-performance
part: 3
tags: [go, postgresql, performance, bulk-insert, query-optimization, pagination]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 09 · Массовые операции и производительность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Нужно вставить 200 тысяч строк в пустую таблицу. Что быстрее всего?

- A) `INSERT` в цикле
- B) `INSERT` в цикле внутри транзакции
- C) `Batch`
- D) `CopyFrom`

<details>
<summary>Ответ</summary>


**D.** Поток строк без разбора SQL. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Страница из 50 заказов делает 51 запрос. Как это называется?

<details>
<summary>Ответ</summary>


N+1; строки забирают одним запросом с `ANY`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему `unnest` удобнее `COPY` для обновления цен?

<details>
<summary>Ответ</summary>


Допускает `ON CONFLICT` и `RETURNING`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что покажет `Seq Scan` в плане?

<details>
<summary>Ответ</summary>


База читает всю таблицу. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Чем опасен `EXPLAIN ANALYZE DELETE`?

<details>
<summary>Ответ</summary>


Он выполнит удаление. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему страница 20 000 открывается медленно?

<details>
<summary>Ответ</summary>


`OFFSET` читает все пропущенные строки. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Выгрузка миллиона строк съела память. Что изменить?

<details>
<summary>Ответ</summary>


`ForEachRow` вместо `CollectRows`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Оценка плана — 10 строк, на деле 100 тысяч. Первый шаг?

<details>
<summary>Ответ</summary>


`ANALYZE`: статистика устарела. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Запрос замедлился после пятого выполнения. Почему?

<details>
<summary>Ответ</summary>


База перешла на общий план. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Третий запрос пачки упал, транзакции явно не было. Что с первыми двумя?

<details>
<summary>Ответ</summary>


Отменены: у пачки неявная общая транзакция. → [Экспертная теория](expert.ru.md)


</details>
