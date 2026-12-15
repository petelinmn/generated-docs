---
title: "Изменение данных: экспертная теория"
lang: ru
track: sql
kind: module
doc: expert
slug: 05-data-modification
part: 1
tags: [insert, update, delete, merge, upsert, returning, on-conflict, truncate, identity, transaction]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Изменение данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**MVCC.** `UPDATE` в PostgreSQL не меняет строку на месте: создаётся новая версия, старая помечается устаревшей и позже убирается `VACUUM`. Поэтому массовые обновления раздувают таблицу, а `UPDATE`, не меняющий проиндексированные столбцы, может использовать HOT-обновление.

**ON CONFLICT.** Использует уникальный индекс как арбитр: пробная вставка, при конфликте — обновление найденной строки под блокировкой. `DO UPDATE` обязательно указывает конфликтную цель; `DO NOTHING` — нет. Одна команда не может обновить одну строку дважды (ошибка «cannot affect row a second time»).

**MERGE.** Для каждой строки источника ищет совпадение с целью; в отличие от `ON CONFLICT` не требует уникального индекса, но при конкурентной вставке может сам нарушить уникальность и завершиться ошибкой. В PostgreSQL 17 появились `RETURNING`/`merge_action()` и `WHEN NOT MATCHED BY SOURCE`.

**RETURNING.** Возвращает строки в виде после изменения (для `DELETE` — удалённые); можно использовать внутри CTE.

**Последовательности.** `nextval` не транзакционен: значение «потрачено» даже при откате.

## Справочник

| Команда | Назначение | Замечание |
|---|---|---|
| `INSERT ... VALUES/SELECT` | добавление | `DEFAULT` для пропущенных столбцов |
| `UPDATE ... SET ... WHERE` | изменение | без `WHERE` — все строки |
| `DELETE ... WHERE` | удаление | без `WHERE` — все строки |
| `RETURNING` | затронутые строки | работает в CTE |
| `ON CONFLICT DO NOTHING/UPDATE` | upsert | нужен уникальный индекс |
| `MERGE` | вставка/обновление/удаление по сопоставлению | PG 15+, расширен в 17 |
| `UPDATE ... FROM`, `DELETE ... USING` | изменение по другой таблице | дубли в источнике — неопределённость |
| `TRUNCATE` | быстрая очистка | блокирует таблицу |
| `OVERRIDING SYSTEM VALUE` | явный identity | для `ALWAYS` |

## Подвохи

### Подвох 1. `UPDATE`/`DELETE` без `WHERE`

Затрагивают всю таблицу (проверено: `UPDATE ... price*1.1` изменил 4 строки); выполняйте в транзакции.

### Подвох 2. Identity не ручной

`GENERATED ALWAYS` отвергает явный `id` (проверено).

### Подвох 3. `DO NOTHING` ничего не возвращает

`RETURNING` пуст при конфликте (проверено).

### Подвох 4. Пропуски в `id`

Откаты и ошибки тратят значения последовательности: `Z9` получил 10 (проверено).

### Подвох 5. Ошибка в многострочном `INSERT`

Вся команда откатывается: `Q1` не вставился ни разу (проверено).

### Подвох 6. `CHECK` нужен явно

Цена `-1` вставилась без ошибки, потому что ограничения на неё нет (проверено).

## Чек-лист code review

- [ ] Массовые `UPDATE`/`DELETE` проверены `SELECT` с тем же `WHERE` и выполняются в транзакции.
- [ ] «Вставить или обновить» — `ON CONFLICT`/`MERGE`, а не `SELECT` + `INSERT`.
- [ ] Источник для `UPDATE FROM`/`MERGE` без дубликатов по ключу.
- [ ] Нужные значения возвращаются через `RETURNING`, а не повторным запросом.
- [ ] Пакеты большие, но разбиты на части разумного размера.
- [ ] Ограничения (`CHECK`, `NOT NULL`) защищают данные от плохих значений.

## Вопросы с собеседований

**1. Что возвращает `RETURNING`?**

<details><summary>Ответ</summary>

Значения затронутых строк после изменения, включая сгенерированные `id`.

</details>

**2. (Подвох) (Подвох) Что произойдёт при `UPDATE items SET price = price * 1.1`?**

<details><summary>Ответ</summary>

Изменятся все строки: нет `WHERE` (проверено: 4).

</details>

**3. Чем `DO NOTHING` отличается от `DO UPDATE`?**

<details><summary>Ответ</summary>

Первый пропускает конфликтную строку, второй обновляет существующую.

</details>

**4. Что такое `EXCLUDED`?**

<details><summary>Ответ</summary>

Строка, которую пытались вставить, внутри `DO UPDATE`.

</details>

**5. (Подвох) (Подвох) Откатывается ли значение identity при `ROLLBACK`?**

<details><summary>Ответ</summary>

Нет: последовательности нетранзакционны, образуются пропуски.

</details>

**6. Зачем `MERGE`, если есть `ON CONFLICT`?**

<details><summary>Ответ</summary>

Сопоставление по произвольному условию и разные действия (обновить/вставить/удалить), без уникального индекса.

</details>

**7. Что делает `merge_action()`?**

<details><summary>Ответ</summary>

В `RETURNING` показывает INSERT/UPDATE/DELETE для строки (PostgreSQL 17).

</details>

**8. (Подвох) (Подвох) Если вторая строка многострочного `INSERT` нарушает уникальность, вставится ли первая?**

<details><summary>Ответ</summary>

Нет: команда атомарна (проверено на `Q1`).

</details>

**9. Чем `TRUNCATE` отличается от `DELETE` без `WHERE`?**

<details><summary>Ответ</summary>

Не сканирует строки, быстрее, берёт сильную блокировку таблицы.

</details>

**10. Как атомарно «вставить или обновить»?**

<details><summary>Ответ</summary>

`INSERT ... ON CONFLICT (key) DO UPDATE`.

</details>

## Шпаргалка

```text
INSERT … RETURNING   UPDATE/DELETE без WHERE = вся таблица
upsert: ON CONFLICT (key) DO UPDATE SET … = EXCLUDED.…
MERGE + merge_action()   UPDATE FROM / DELETE USING
tx: BEGIN…ROLLBACK   identity с дырами
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [PostgreSQL: Data Manipulation](https://www.postgresql.org/docs/17/dml.html)
- [PostgreSQL: INSERT](https://www.postgresql.org/docs/17/sql-insert.html)
- [PostgreSQL: MERGE](https://www.postgresql.org/docs/17/sql-merge.html)
- [PostgreSQL: Returning Data From Modified Rows](https://www.postgresql.org/docs/17/dml-returning.html)
