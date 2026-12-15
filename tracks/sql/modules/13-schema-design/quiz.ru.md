---
title: "Квиз: проектирование схемы"
lang: ru
track: sql
kind: module
doc: quiz
slug: 13-schema-design
part: 3
tags: [schema-design, normalization, denormalization, surrogate-key, many-to-many, soft-delete, temporal-data, jsonb, multi-tenancy, foreign-key]
status: draft
updated: 2026-12-15
---

# Квиз: проектирование схемы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какая проблема у плоской таблицы с дублирующимся email?

- A) слишком быстрые запросы
- B) аномалия обновления
- C) нет первичного ключа
- D) нельзя `SELECT`

<details><summary>Ответ</summary>

**B.** Данные противоречат друг другу.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как хранить связь «студент — курс»?

- A) список курсов в строке студента
- B) столбец `course_id` в студенте
- C) отдельный столбец на курс
- D) таблица-связка с составным ключом

<details><summary>Ответ</summary>

**D.** Составной PK запрещает дубли.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Зачем в `order_items` столбец `unit_price`?

- A) снимок цены на момент заказа
- B) ошибка проектирования
- C) для индекса
- D) для `JOIN`

<details><summary>Ответ</summary>

**A.** Цена в `products` меняется.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает внешний ключ `orders.customer_id`?

- A) ускоряет запросы
- B) шифрует
- C) запрещает ссылку на несуществующего клиента
- D) создаёт клиента

<details><summary>Ответ</summary>

**C.** Проверено ошибкой.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Какое соглашение для внешнего ключа на клиента?

- A) `cust`
- B) `customer_id`
- C) `CustomerFK`
- D) `c`

<details><summary>Ответ</summary>

**B.** `<сущность>_id`.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Как сделать `email` уникальным только среди неудалённых?

- A) обычный `UNIQUE`
- B) `CHECK`
- C) частичный уникальный индекс `WHERE deleted_at IS NULL`
- D) триггер на `SELECT`

<details><summary>Ответ</summary>

**C.** Проверено.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как запретить пересекающиеся периоды цены?

- A) `EXCLUDE USING gist` по диапазону
- B) `UNIQUE (valid)`
- C) `CHECK (valid > 0)`
- D) индекс B-tree

<details><summary>Ответ</summary>

**A.** Нужен `btree_gist` для `=` по ключу.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Для чего `jsonb` с GIN?

- A) для основной структуры данных
- B) для денег
- C) для первичных ключей
- D) для разреженных атрибутов и поиска по содержимому

<details><summary>Ответ</summary>

**D.** Оператор `@>`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Зачем `tenant_id` в составном внешнем ключе?

- A) для скорости
- B) чтобы строки не ссылались на данные другого арендатора
- C) чтобы удалять каскадом
- D) для сортировки

<details><summary>Ответ</summary>

**B.** Проверено ошибкой.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Какой антипаттерн — `owner_type` + `owner_id`?

- A) EAV
- B) мягкое удаление
- C) полиморфная ссылка без внешнего ключа
- D) партиционирование

<details><summary>Ответ</summary>

**C.** Нет ссылочной целостности.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Чем плохи случайные `uuid` v4 как первичный ключ?

- A) слишком короткие
- B) не уникальны
- C) запрещены в PostgreSQL
- D) вставки разбросаны по всему B-tree и ключ занимает 16 байт

<details><summary>Ответ</summary>

**D.** Размер ключа повторяется во всех индексах.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что должно входить в уникальный ключ партиционированной таблицы?

- A) ключ партиционирования
- B) любой индекс
- C) столбец `id`
- D) `NULL`

<details><summary>Ответ</summary>

**A.** Иначе уникальность нельзя гарантировать.
→ [Экспертная](expert.ru.md)

</details>
