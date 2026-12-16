---
title: "Упражнения: таблицы и типы данных"
lang: ru
track: oracle
kind: module
doc: exercises
slug: 02-tables-and-data-types
part: 1
tags: [oracle, data-types, null, sequence, identity, constraints, ddl, temporary-table]
status: draft
updated: 2026-12-16
---

# Упражнения: таблицы и типы данных

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Строки за день

Выберите строки за 16 декабря 2026 года, не теряя время и не применяя функцию к столбцу.

<details><summary>Подсказка</summary>

Полуинтервал.

</details>

<details><summary>Решение</summary>

```sql
SELECT * FROM d WHERE happened >= DATE '2026-12-16' AND happened < DATE '2026-12-17';
```

</details>

## 2. Правильная схема

Спроектируйте таблицу платежей: ключ, дата, положительная сумма с копейками, трёхбуквенный код валюты.

<details><summary>Подсказка</summary>

Ограничения с именами и `REGEXP_LIKE`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE payment (
  id       NUMBER GENERATED ALWAYS AS IDENTITY CONSTRAINT payment_pk PRIMARY KEY,
  paid_on  DATE NOT NULL,
  amount   NUMBER(12,2) NOT NULL CONSTRAINT payment_amount_ck CHECK (amount > 0),
  currency VARCHAR2(3 CHAR) NOT NULL CONSTRAINT payment_currency_ck CHECK (REGEXP_LIKE(currency, '^[A-Z]{3}$', 'c'))
);
INSERT INTO payment (paid_on, amount, currency) VALUES (DATE '2026-12-16', 10.005, 'EUR');
INSERT INTO payment (paid_on, amount, currency) VALUES (DATE '2026-12-16', -5, 'EUR');
INSERT INTO payment (paid_on, amount, currency) VALUES (DATE '2026-12-16', 5, 'eur');
SELECT id, paid_on, amount, currency FROM payment;
```

</details>

## 3. Мягкая проверка

Преобразуйте строку в число так, чтобы неверное значение давало `-1`, а не ошибку.

<details><summary>Подсказка</summary>

`CAST … DEFAULT … ON CONVERSION ERROR`.

</details>

<details><summary>Решение</summary>

```sql
SELECT CAST('12x' AS NUMBER DEFAULT -1 ON CONVERSION ERROR) FROM dual;
```

</details>
