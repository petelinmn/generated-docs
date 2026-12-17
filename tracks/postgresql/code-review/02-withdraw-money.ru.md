---
title: "02 · Списание со счёта"
lang: ru
track: postgresql
kind: code-review
doc: task
slug: 02-withdraw-money
part: 2
tags: [code-review]
versions: "PostgreSQL 17 (postgres:17-alpine), psycopg 3"
status: draft
updated: 2026-12-16
---


# 02 · Списание со счёта 🟡

🌐 **Русский** · [English](02-withdraw-money.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Сервис списывает деньги со счёта. Он выполняет три запроса подряд, каждый отдельным оператором (режим autocommit, без `BEGIN`). Таблицы:

```sql
accounts(id, balance numeric CHECK (balance >= 0))
ledger(id, account_id, amount)     -- журнал операций; ссылочной связи со счётами нет (старая таблица)
```

Требования:

- Списывать можно только положительную сумму и только если денег хватает.
- Два одновременных списания не должны вместе потратить больше, чем на счёте.
- Каждое списание оставляет запись в журнале, и журнал не расходится со счётом.

Сервис сам проверяет, что `balance >= amount`, и считает `new_balance = balance - amount`.

## Код

`withdraw_money.sql`:

```sql
-- 1. The service reads the balance and checks that it covers the amount.
SELECT balance FROM accounts WHERE id = %(id)s;

-- 2. The service writes the new balance it has calculated (balance - amount).
UPDATE accounts SET balance = %(new_balance)s WHERE id = %(id)s;

-- 3. The service records the operation.
INSERT INTO ledger (account_id, amount) VALUES (%(id)s, -%(amount)s);
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 1 блокер и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 1 · важно · никто не проверяет, что сумма положительна**

Требование — списывать только положительную сумму. Для `amount = -50` проверка «хватает ли денег» проходит, `new_balance = 150`, и «списание» превращается в пополнение с отрицательной записью в журнале. Проверка `amount > 0` должна быть и в базе (в `WHERE`), а не только в клиенте.

**Комментарий к PR:** «Добавь `amount > 0` в условие»

</details>

<details><summary>Проблема 2</summary>

**Строка 2 · блокер · проверка и запись разделены: потерянное обновление**

Между `SELECT` и `UPDATE` другая сессия успевает прочитать то же старое значение. Обе видят `100`, обе списывают `80` и записывают абсолютное `new_balance = 20`: со счёта ушло `80`, а журнал говорит `160`. Уровень `READ COMMITTED` от этого не защищает, `CHECK (balance >= 0)` тоже: оба результата допустимы. Нужна одна атомарная команда `UPDATE ... SET balance = balance - $1 WHERE ... AND balance >= $1` (или `SELECT ... FOR UPDATE` внутри транзакции).

**Комментарий к PR:** «Блокер: вычитай в самом `UPDATE` под защитой `WHERE balance >= ...`»

</details>

<details><summary>Проблема 3</summary>

**Строка 7 · важно · списание и запись в журнал не атомарны**

Три оператора в режиме autocommit — три независимые транзакции. Если после `UPDATE` сервис упал или таблица журнала недоступна, деньги списаны, а записи нет, и журнал расходится со счётом, что прямо запрещено требованием. Либо одна транзакция (`BEGIN ... COMMIT`), либо один оператор с CTE `WITH debited AS (UPDATE ... RETURNING ...) INSERT ...`.

**Комментарий к PR:** «Сделай списание и журнал одной транзакцией»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 8.** Значения подставляются как параметры драйвера (`%(id)s`), а не склеиваются в строку, поэтому SQL-инъекции тут нет. Замечание к этой строке — только про атомарность, она посчитана.

</details>

<details><summary>Замечания вне счёта</summary>

Отсутствие внешнего ключа `ledger.account_id → accounts.id` стоит отметить, но это старая таблица за рамками PR.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/withdraw_money.sql](code/fixed/withdraw_money.sql), [code/tests/test_withdraw_money.py](code/tests/test_withdraw_money.py).

```bash
cd tracks/postgresql/code-review/code
uv run pytest tests/test_withdraw_money.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Транзакции](../modules/06-transactions/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [PostgreSQL: Transaction isolation (Read Committed)](https://www.postgresql.org/docs/17/transaction-iso.html#XACT-READ-COMMITTED)
- [PostgreSQL: Explicit locking (row-level locks)](https://www.postgresql.org/docs/17/explicit-locking.html#LOCKING-ROWS)
- [PostgreSQL: WITH queries (data-modifying statements)](https://www.postgresql.org/docs/17/queries-with.html#QUERIES-WITH-MODIFYING)

</details>
