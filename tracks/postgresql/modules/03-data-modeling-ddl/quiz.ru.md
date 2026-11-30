---
title: "Квиз: проектирование схемы"
lang: ru
track: postgresql
kind: module
doc: quiz
slug: 03-data-modeling-ddl
part: 1
tags: [ddl, primary-key, foreign-key, constraints]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Квиз: проектирование схемы

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Тип для денежной суммы?

- A) `numeric(12,2)`
- B) `double precision`
- C) `text`

<details><summary>Ответ</summary>

**A.** `double precision` приближён, `text` не считает.

</details>

## 2. 🟢 Что гарантирует `PRIMARY KEY`? (несколько)

- A) Уникальность
- B) `NOT NULL`
- C) Отсутствие пропусков в номерах

<details><summary>Ответ</summary>

**A, B.**

</details>

## 3. 🟢 Где надёжно обеспечить уникальный email?

- A) Проверкой в приложении перед вставкой
- B) `UNIQUE` в таблице
- C) `DEFAULT`

<details><summary>Ответ</summary>

**B.** Две параллельные транзакции обе пройдут проверку в коде.

</details>

## 4. 🟢 Найдите проблему (заказ без клиента невозможен по смыслу)

```sql
CREATE TABLE orders (id bigint PRIMARY KEY, customer_id bigint REFERENCES customers(id));
```

<details><summary>Ответ</summary>

Нет `NOT NULL` у `customer_id`.

</details>

## 5. 🟡 Действие внешнего ключа по умолчанию?

- A) `CASCADE`
- B) `SET NULL`
- C) `NO ACTION`

<details><summary>Ответ</summary>

**C.**

</details>

## 6. 🟡 Что создаёт индекс автоматически? (несколько)

- A) `PRIMARY KEY`
- B) `UNIQUE`
- C) `REFERENCES`
- D) `CHECK`

<details><summary>Ответ</summary>

**A, B.**

</details>

## 7. 🟡 Значения статуса часто добавляют и удаляют. Что выбрать?

- A) enum
- B) таблицу-справочник
- C) `boolean`

<details><summary>Ответ</summary>

**B.** Значение enum удалить нельзя.

</details>

## 8. 🟡 Можно ли вставить значение в столбец `GENERATED ALWAYS AS (net + tax) STORED`?

<details><summary>Ответ</summary>

Нет: ошибка `cannot insert a non-DEFAULT value`.

</details>

## 9. 🔴 Что произойдёт?

```sql
CREATE TABLE u (x int UNIQUE);
INSERT INTO u VALUES (NULL), (NULL);
```

- A) Обе строки вставятся
- B) Ошибка уникальности

<details><summary>Ответ</summary>

**A.** Для запрета нужно `NULLS NOT DISTINCT`.

</details>

## 10. 🔴 Что вернёт запрос?

```sql
SELECT 'abcdef'::varchar(3);
```

<details><summary>Ответ</summary>

`abc`: явное приведение обрезает, а вставка в столбец дала бы ошибку.

</details>

## 11. 🔴 Когда проверяется `DEFERRABLE INITIALLY DEFERRED` внешний ключ?

- A) После каждой строки
- B) При `COMMIT`
- C) Никогда

<details><summary>Ответ</summary>

**B.**

</details>

## 12. 🔴 Открытый вопрос: как переименовать столбец без простоя?

<details><summary>Ответ</summary>

Сам `RENAME` быстр, но старая версия приложения сломается. Расширить (новый столбец), писать в оба, перенести данные, переключить чтение, удалить старый.

</details>
