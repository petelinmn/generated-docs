---
title: "Квиз: соединения и словари"
lang: ru
track: clickhouse
kind: module
doc: quiz
slug: 07-joins-and-dictionaries
part: 2
tags: [clickhouse, joins, asof-join, dictionaries, denormalization, hash-join]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Квиз: соединения и словари

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Из какой таблицы строится хеш-таблица при обычном хеш-соединении?

a) из левой / the left
b) из правой / the right
c) из обеих / both

<details><summary>Ответ</summary>

**b.** Левая читается потоком, правая загружается в память.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код?

```sql
SELECT r.name = '' AS empty, r.name IS NULL AS is_null
FROM (SELECT 1 AS id) AS l
LEFT JOIN (SELECT 2 AS id, 'x' AS name) AS r ON r.id = l.id;
```

<details><summary>Ответ</summary>

`1, 0`: пары нет, имя заполнено пустой строкой, а не `NULL`.

→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что оставляет `LEFT ANTI JOIN`?

a) левые строки без пары / left rows without a match
b) левые строки с парой / left rows with a match
c) правые строки без пары / right rows without a match

<details><summary>Ответ</summary>

**a.** Строки с парой оставляет `SEMI`, а правые без пары — `RIGHT ANTI`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какая функция читает атрибут из словаря?

a) `joinGet`
b) `dictGet`
c) `lookup`

<details><summary>Ответ</summary>

**b.** `joinGet` читает из таблицы с движком `Join`; функции `lookup` нет.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какое условие подходит для `ASOF JOIN`?

a) `ON a.k = b.k AND a.ts >= b.ts`
b) `ON a.ts >= b.ts`
c) `ON a.k = b.k`

<details><summary>Ответ</summary>

**a.** Нужны равенства по ключам и одно неравенство последним.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Словарь с `LIFETIME(0)`. В источник добавили ключ. Что вернёт `dictGet`?

a) новое значение / the new value
b) значение по умолчанию до перезагрузки / the default until reloaded
c) ошибку / an error

<details><summary>Ответ</summary>

**b.** Периодическое обновление выключено; нужен `SYSTEM RELOAD DICTIONARY`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди ошибку: `SELECT u.id FROM users u LEFT JOIN orders o ON o.user_id = u.id WHERE o.id IS NULL` — «пользователи без заказов».

<details><summary>Ответ</summary>

При `join_use_nulls = 0` у отсутствующей пары `o.id = 0`, а не `NULL`, и результат пуст. Нужен `LEFT ANTI JOIN`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Правая сторона не помещается в память. Что поможет? (несколько)

a) `join_algorithm = 'grace_hash'`
b) фильтр в подзапросе / a filter in a subquery
c) `join_use_nulls = 1`
d) `full_sorting_merge`

<details><summary>Ответ</summary>

**a, b, d.** `join_use_nulls` меняет только значения в результате.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему сумма выросла вдвое после добавления соединения со справочником?

<details><summary>Ответ</summary>

В справочнике две строки на ключ, и `ALL JOIN` размножил строки фактов. ClickHouse не гарантирует уникальность; нужно убрать дубли или использовать `ANY` / словарь.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: таблица событий на миллиарды строк и справочник пользователей на 5 млн. В отчётах нужны тариф и страна. Как построить модель?

<details><summary>Ключевые пункты ответа</summary>

- Решить, нужно значение на момент события или текущее.
- На момент события: записывать колонки `LowCardinality` в таблицу фактов при вставке.
- Текущее: хранить `user_id`, атрибуты брать из словаря (`HASHED`), оценить память.
- Если отчёты фиксированы — предагрегировать представлением.
- Обычный `JOIN` оставить для разовых запросов, фильтруя правую сторону.

→ [Экспертная теория](expert.ru.md)

</details>
