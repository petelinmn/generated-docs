---
title: "DDL и ограничения: экспертная теория"
lang: ru
track: sql
kind: module
doc: expert
slug: 06-ddl-and-constraints
part: 1
tags: [ddl, constraints, primary-key, foreign-key, check, data-types, alter-table, identity]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# DDL и ограничения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Хранение.** Ограничения — объекты каталога (`pg_constraint`). `PRIMARY KEY` и `UNIQUE` реализуются уникальным B-tree индексом, который создаётся автоматически; внешний ключ индекса на дочерней стороне **не создаёт** — его нужно добавить вручную, иначе удаление родителя и соединения сканируют дочернюю таблицу.

**Проверка.** `NOT NULL` и `CHECK` вычисляются при вставке/изменении строки. Внешние ключи реализованы системными триггерами; `DEFERRABLE` переносит проверку на конец транзакции. Exclusion-ограничения используют индекс GiST/SP-GiST.

**Изменение схемы.** Большинство `ALTER TABLE` берут блокировку `ACCESS EXCLUSIVE`. Добавление столбца с константным `DEFAULT` в современных версиях PostgreSQL не переписывает таблицу; смена типа обычно переписывает. DDL в PostgreSQL транзакционный (проверено выше); в других СУБД, например MySQL, DDL обычно неявно фиксирует транзакцию.

**Имена.** Автоматические имена (`books_pkey`, `books_isbn_key`, `books_pages_check`) зависят от СУБД: для миграций задавайте имена явно.

## Справочник

| Ограничение | Синтаксис | Поведение с `NULL` |
|---|---|---|
| `NOT NULL` | `col t NOT NULL` | запрещает `NULL` |
| `PRIMARY KEY` | `PRIMARY KEY (a,b)` | `UNIQUE` + `NOT NULL`, одна на таблицу |
| `UNIQUE` | `UNIQUE (a,b)` | несколько `NULL` допустимы (`NULLS NOT DISTINCT` — нет) |
| `CHECK` | `CHECK (expr)` | условие `NULL` проходит |
| `FOREIGN KEY` | `REFERENCES t(c)` | строка с `NULL` в ключе не проверяется (`MATCH SIMPLE`) |
| `EXCLUDE` | `EXCLUDE USING gist (...)` | `NULL` не конфликтуют |
| `DEFAULT` | `DEFAULT expr` | не срабатывает на явный `NULL` |
| `GENERATED` | `AS IDENTITY` / `AS (expr) STORED` | значение задаёт база |

## Подвохи

### Подвох 1. `CHECK` и `NULL`

`CHECK (a < b)` пропустил строки `(NULL, 1)` и `(1, NULL)` (проверено: 2 строки). Нужен ещё `NOT NULL`.

### Подвох 2. `UNIQUE` и `NULL`

В `UNIQUE (a,b)` вставились две строки `(1, NULL)` (проверено). `NULLS NOT DISTINCT` (PostgreSQL 15+) это запрещает.

### Подвох 3. Явный `NULL` и `DEFAULT`

`INSERT ... (id, n) VALUES (2, NULL)` записал `NULL`, а не `5` (проверено). Чтобы взять умолчание, используйте ключевое слово `DEFAULT`.

### Подвох 4. Identity с ручным значением

После `INSERT ... (id) VALUES (10)` последовательность выдала 1 (проверено): возможен конфликт с первичным ключом.

### Подвох 5. Нет индекса на внешний ключ

PostgreSQL не создаёт его сам; без индекса `DELETE` родителя сканирует всю дочернюю таблицу.

### Подвох 6. `NOT NULL` без умолчания

`ADD COLUMN b int NOT NULL` в непустую таблицу — ошибка «contains null values» (проверено).

### Подвох 7. `timestamp` против `timestamptz`

`timestamp` игнорирует зону: `'2026-03-01 10:00+02'` в `timestamptz` стало `12:00+04`, а без зоны хранится `10:00` как есть (проверено).

## Чек-лист code review

- [ ] У каждой таблицы есть первичный ключ.
- [ ] Внешние ключи покрыты индексами на дочерней стороне.
- [ ] Деньги — `numeric`, моменты — `timestamptz`, не `float` и не `timestamp`.
- [ ] Инварианты (`NOT NULL`, `CHECK`, `UNIQUE`) заданы в схеме, а не только в коде.
- [ ] Ограничения названы явно.
- [ ] Миграции на больших таблицах учитывают блокировки (`NOT VALID`, `CONCURRENTLY`).
- [ ] `ON DELETE CASCADE` оправдан и не уничтожит лишнего.

## Вопросы с собеседований

**1. Чем `PRIMARY KEY` отличается от `UNIQUE`?**

<details><summary>Ответ</summary>

`PRIMARY KEY` = `UNIQUE` + `NOT NULL`, один на таблицу. `UNIQUE` допускает `NULL`, их может быть несколько.

</details>

**2. (Подвох) (Подвох) Сколько строк `(1, NULL)` можно вставить в `UNIQUE (a,b)`?**

<details><summary>Ответ</summary>

Сколько угодно: `NULL` не равны друг другу (проверено: 2). С `NULLS NOT DISTINCT` — одну.

</details>

**3. (Подвох) (Подвох) Пройдёт ли строка `(NULL, 1)` через `CHECK (a < b)`?**

<details><summary>Ответ</summary>

Да: условие даёт `NULL`, а `CHECK` отвергает только ложь.

</details>

**4. Зачем нужен индекс на столбце внешнего ключа?**

<details><summary>Ответ</summary>

PostgreSQL его не создаёт; без индекса удаление родителя и соединения сканируют дочернюю таблицу.

</details>

**5. Чем `NO ACTION` отличается от `RESTRICT`?**

<details><summary>Ответ</summary>

Оба запрещают, но `NO ACTION` проверяется в конце команды и может быть отложен (`DEFERRABLE`), `RESTRICT` — сразу.

</details>

**6. Что делает `NOT VALID`?**

<details><summary>Ответ</summary>

Добавляет ограничение без проверки существующих строк, новые проверяются; позже `VALIDATE CONSTRAINT`.

</details>

**7. (Подвох) (Подвох) Почему `numeric(5,2)` не вместит 12345.678?**

<details><summary>Ответ</summary>

Три знака до запятой максимум: ошибка «numeric field overflow» (проверено).

</details>

**8. Почему для денег `numeric`, а не `double precision`?**

<details><summary>Ответ</summary>

`double precision` неточен: `0.1+0.2 <> 0.3` (проверено), `numeric` точен.

</details>

**9. Транзакционен ли DDL?**

<details><summary>Ответ</summary>

В PostgreSQL да: `ALTER` внутри `BEGIN ... ROLLBACK` откатывается (проверено). В MySQL обычно нет (неявный commit).

</details>

**10. Что такое exclusion-ограничение?**

<details><summary>Ответ</summary>

Обобщённая уникальность по оператору, например «нет пересекающихся интервалов» (`EXCLUDE USING gist`).

</details>

**11. (Подвох) (Подвох) Что даёт явный `NULL` в столбце с `DEFAULT`?**

<details><summary>Ответ</summary>

`NULL`, а не умолчание (проверено).

</details>

**12. Identity или `serial`?**

<details><summary>Ответ</summary>

Identity — стандарт SQL, и последовательность принадлежит столбцу строго; `serial` — старое сокращение.

</details>

## Шпаргалка

```text
тип: numeric деньги, timestamptz моменты   PK = UNIQUE + NOT NULL
UNIQUE и CHECK пропускают NULL   FK без индекса = медленно
NOT VALID → VALIDATE   DDL транзакционен (PG)
NULLS NOT DISTINCT   DEFAULT ≠ явный NULL
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL: Data Types](https://www.postgresql.org/docs/17/datatype.html)
- [PostgreSQL: ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
