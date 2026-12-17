---
title: "01 · Таблица платежей"
lang: ru
track: postgresql
kind: code-review
doc: task
slug: 01-payments-table
part: 1
tags: [code-review]
versions: "PostgreSQL 17 (postgres:17-alpine), psycopg 3"
status: draft
updated: 2026-12-16
---


# 01 · Таблица платежей 🟢

🌐 **Русский** · [English](01-payments-table.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Миграция, которая создаёт таблицу платежей. Таблица `orders(id)` уже есть.

Требования:

- Суммы хранятся **точно**: платёж `16777217` должен читаться из базы именно таким.
- Момент оплаты однозначен для пользователей из разных часовых поясов.
- Статус — одно из `pending`, `paid`, `refunded`; сумма положительная; сумму, валюту и статус указывать обязательно.
- Платёж принадлежит существующему заказу. Платежи заказа читают на каждой странице заказа (таблица быстро вырастет).

## Код

`payments_table.sql`:

```sql
CREATE TABLE payments (
    id        serial PRIMARY KEY,
    order_id  integer,
    amount    real,
    currency  varchar(3),
    status    text,
    paid_at   timestamp DEFAULT now()
);
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**6 проблем:** 1 блокер, 4 важные и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 2 · мелочь · `serial` вместо identity-столбца**

`serial` — это последовательность с привязкой по соглашению: права на неё выдаются отдельно, а в `id` всё равно можно вставить своё значение. Для нового кода рекомендуется `GENERATED ALWAYS AS IDENTITY` (стандарт SQL).

**Комментарий к PR:** «Используй `GENERATED ALWAYS AS IDENTITY`»

</details>

<details><summary>Проблема 2</summary>

**Строка 3 · важно · нет внешнего ключа и `NOT NULL` у `order_id`**

Платёж на несуществующий заказ или вовсе без заказа вставляется без ошибки, а при удалении заказа остаются сироты. Требование «принадлежит существующему заказу» выполняет только `NOT NULL REFERENCES orders (id)`.

**Комментарий к PR:** «Добавь `NOT NULL REFERENCES orders (id)`»

</details>

<details><summary>Проблема 3</summary>

**Строка 4 · блокер · деньги в типе `real`**

`real` — число с плавающей точкой на 4 байта, в нём около 7 значащих цифр: сумма `16777217` читается как `16777216`, а копейки накапливают погрешность при суммировании. Для денег нужен `numeric(p, s)` (точно, но медленнее) или целое число копеек в `bigint`.

**Комментарий к PR:** «Блокер: для денег `numeric` или целые копейки, не `real`»

</details>

<details><summary>Проблема 4</summary>

**Строка 6 · важно · сумма, валюта и статус без ограничений**

Любая строка годится как статус, сумма может быть отрицательной или `NULL`, валюты может не быть. Правила данных, которые не защищены базой, нарушит первая же ошибка в приложении или ручной `INSERT`. Нужны `NOT NULL`, `CHECK (amount > 0)` и `CHECK (status IN (...))` (или `enum`).

**Комментарий к PR:** «Перенеси правила в `NOT NULL` и `CHECK`»

</details>

<details><summary>Проблема 5</summary>

**Строка 7 · важно · `timestamp` без часового пояса**

`timestamp` хранит «настенные часы» и молча отбрасывает смещение из входной строки: `12:00+03` сохранится как `12:00`, то есть на три часа раньше настоящего момента. Требование — однозначный момент, а это `timestamptz` (внутри хранится UTC). Заодно колонка может быть `NOT NULL`: оплата без времени не имеет смысла.

**Комментарий к PR:** «Нужен `timestamptz`»

</details>

<details><summary>Проблема 6</summary>

**Строка 8 · важно · нет индекса по `order_id`**

Платежи читают по заказу на каждой странице, а PostgreSQL не создаёт индекс под внешний ключ сам (только под `PRIMARY KEY` и `UNIQUE`). На большой таблице запрос превращается в чтение всех строк, а удаление заказа — в сканирование таблицы платежей. Нужен `CREATE INDEX ... ON payments (order_id)`.

**Комментарий к PR:** «Нужен индекс под внешний ключ»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 5.** `varchar(3)` для кода валюты — нормально: в PostgreSQL ограничение длины ничего не стоит по скорости, а три буквы ISO 4217 — это настоящее правило данных. Замечание тут — только про `NOT NULL`, оно уже учтено.

</details>

<details><summary>Замечания вне счёта</summary>

Если на странице заказа читаются только платежи со статусом `paid`, можно взять частичный индекс; пока это преждевременно.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/payments_table.sql](code/fixed/payments_table.sql), [code/tests/test_payments_table.py](code/tests/test_payments_table.py).

```bash
cd tracks/postgresql/code-review/code
uv run pytest tests/test_payments_table.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Проектирование схемы и DDL](../modules/03-data-modeling-ddl/overview.ru.md)
- [Индексы](../modules/05-indexes/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [PostgreSQL: Numeric types](https://www.postgresql.org/docs/17/datatype-numeric.html)
- [PostgreSQL: Date/Time types](https://www.postgresql.org/docs/17/datatype-datetime.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL: CREATE TABLE (identity columns)](https://www.postgresql.org/docs/17/sql-createtable.html)

</details>
