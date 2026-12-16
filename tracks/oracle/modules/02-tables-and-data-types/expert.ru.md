---
title: "Таблицы и типы данных: экспертная теория"
lang: ru
track: oracle
kind: module
doc: expert
slug: 02-tables-and-data-types
part: 1
tags: [oracle, data-types, null, sequence, identity, constraints, ddl, temporary-table]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Таблицы и типы данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Неявные преобразования

Сравнивая строковый столбец с числом, Oracle преобразует **столбец** в число, а не число в строку.

```sql
CREATE TABLE c (code VARCHAR2(10));
INSERT INTO c VALUES ('1');
INSERT INTO c VALUES ('A1');
SELECT COUNT(*) FROM c WHERE code = 1;
SELECT COUNT(*) AS found FROM c WHERE code = '1';
```

```text
Table created.

1 row created.

1 row created.

SELECT COUNT(*) FROM c WHERE code = 1
                             *
ERROR at line 1:
ORA-01722: unable to convert string value containing 'A' to a number: CODE
ORA-03302: (ORA-01722 details) invalid string value: A1
Help: https://docs.oracle.com/error-help/db/ora-01722/

     FOUND
----------
         1
```

Отсюда два последствия: запрос падает на первой нечисловой строке, а обычный индекс по `code` не используется, потому что в предикате стоит функция от столбца.

## `CHAR` дополняется пробелами

```sql
CREATE TABLE ch (c CHAR(5), v VARCHAR2(5));
INSERT INTO ch VALUES ('ab', 'ab');
SELECT LENGTH(c) AS len_char, LENGTH(v) AS len_varchar,
       CASE WHEN c = v THEN 'equal' ELSE 'not equal' END AS cmp,
       CASE WHEN c = 'ab' THEN 'equal' ELSE 'not equal' END AS cmp_literal
FROM ch;
```

```text
Table created.

1 row created.

  LEN_CHAR LEN_VARCHAR CMP       CMP_LITER
---------- ----------- --------- ---------
         5           2 not equal equal
```

С литералом `CHAR` сравнивается с дополнением пробелами, а с `VARCHAR2` — посимвольно. Практический вывод: `CHAR` почти никогда не нужен.

## Атомарность на уровне оператора

```sql
CREATE TABLE a (x NUMBER CHECK (x < 3));
INSERT INTO a VALUES (0);
INSERT INTO a SELECT level FROM dual CONNECT BY level <= 5;
SELECT COUNT(*) AS rows_left FROM a;
```

```text
Table created.

1 row created.

INSERT INTO a SELECT level FROM dual CONNECT BY level <= 5
*
ERROR at line 1:
ORA-02290: check constraint (LEARN.SYS_C008889) violated
Help: https://docs.oracle.com/error-help/db/ora-02290/

 ROWS_LEFT
----------
         1
```

Ошибка откатывает весь оператор (все строки `INSERT … SELECT`), но не транзакцию: первая вставка осталась.

Неудачный DDL тоже фиксирует транзакцию:

```sql
CREATE TABLE f (x NUMBER);
INSERT INTO f VALUES (1);
CREATE TABLE f (x NUMBER);
ROLLBACK;
SELECT COUNT(*) AS rows_left FROM f;
```

```text
Table created.

1 row created.

CREATE TABLE f (x NUMBER)
             *
ERROR at line 1:
ORA-00955: name is already used by an existing object
Help: https://docs.oracle.com/error-help/db/ora-00955/

Rollback complete.

 ROWS_LEFT
----------
         1
```

## Справочник

| Тип | Назначение | Пределы |
|---|---|---|
| `NUMBER(p,s)` | точные числа | точность 1–38 |
| `BINARY_FLOAT`, `BINARY_DOUBLE` | двоичные с плавающей точкой | IEEE 754 |
| `VARCHAR2(n BYTE\|CHAR)` | строки | 4000 байт при `MAX_STRING_SIZE=STANDARD`, 32767 при `EXTENDED` |
| `CHAR(n)` | строки фиксированной длины | дополняется пробелами |
| `CLOB`, `BLOB` | большие объекты | — |
| `DATE` | дата и время до секунды | — |
| `TIMESTAMP [WITH [LOCAL] TIME ZONE]` | доли секунды, пояса | до 9 знаков дроби |
| `BOOLEAN` | логический (с 23ai) | `TRUE`, `FALSE`, `NULL` |
| `JSON` | двоичный JSON | — |

`VARCHAR2(3)` по умолчанию считает **байты** (параметр `NLS_LENGTH_SEMANTICS`):

```sql
CREATE TABLE u (c VARCHAR2(3), ch VARCHAR2(3 CHAR));
INSERT INTO u (ch) VALUES ('абв');
INSERT INTO u (c) VALUES ('абв');
```

```text
Table created.

1 row created.

INSERT INTO u (c) VALUES ('абв')
                          *
ERROR at line 1:
ORA-12899: value too large for column "LEARN"."U"."C" (actual: 6, maximum: 3)
Help: https://docs.oracle.com/error-help/db/ora-12899/
```

## `NULL` в ограничениях и сортировке

```sql
CREATE TABLE q (a NUMBER, b NUMBER, CONSTRAINT q_uk UNIQUE (a, b), CONSTRAINT q_ck CHECK (a > 0));
INSERT INTO q VALUES (NULL, NULL);
INSERT INTO q VALUES (NULL, NULL);
INSERT INTO q VALUES (1, NULL);
INSERT INTO q VALUES (1, NULL);
INSERT INTO q VALUES (2, 2);
SELECT a FROM q ORDER BY a;
SELECT a FROM q ORDER BY a DESC;
```

```text
Table created.

1 row created.

1 row created.

1 row created.

INSERT INTO q VALUES (1, NULL)
*
ERROR at line 1:
ORA-00001: unique constraint (LEARN.Q_UK) violated on table LEARN.Q columns (A, B)
ORA-03301: (ORA-00001 details) row with column values (A:1, B:NULL) already exists
Help: https://docs.oracle.com/error-help/db/ora-00001/

1 row created.

         A
----------
         1
         2

         A
----------

         2
         1
```

Строка из одних `NULL` в составном `UNIQUE` не проверяется, а `(1, NULL)` дважды — нарушение. `CHECK` пропускает результат «неизвестно». `NULL` по умолчанию считается самым большим значением: в конце при `ASC`, в начале при `DESC`; управляется `NULLS FIRST | LAST`.

| Ограничение | Действие |
|---|---|
| `PRIMARY KEY` | уникальность и `NOT NULL`, нужен индекс |
| `UNIQUE` | уникальность, `NULL` допустимы |
| `FOREIGN KEY … ON DELETE CASCADE\|SET NULL` | ссылочная целостность; индекс на внешнем ключе сам не создаётся |
| `CHECK` | условие на строку |
| `NOT NULL` | обязательное значение |

## Подвохи

### Подвох 1. Пустая строка — это `NULL`

Обязательное поле, куда пришла `''`, нарушит `NOT NULL`, а `WHERE name <> ''` не вернёт ни одной строки: сравнение с `NULL` даёт «неизвестно».

### Подвох 2. Длина в байтах

Кириллица в UTF-8 занимает по два байта: в `VARCHAR2(3)` три русские буквы не помещаются (пример в справочнике). Пишите `VARCHAR2(3 CHAR)`.

### Подвох 3. Неявное преобразование столбца

Из примера выше: `WHERE code = 1` падает с ORA-01722, стоит в таблице появиться значению `A1`. Сравнивайте строку со строкой.

## Чек-лист code review

- [ ] Даты хранятся в `DATE`/`TIMESTAMP`, суммы — в `NUMBER(p,s)`
- [ ] Длина строк задана в символах (`CHAR`)
- [ ] Есть первичный ключ, `NOT NULL`, `CHECK` и внешние ключи, ограничения названы
- [ ] Внешние ключи проиндексированы там, где родителя меняют или удаляют
- [ ] Код не полагается на непрерывность номеров последовательности
- [ ] Нет сравнений столбца с литералом другого типа

## Пример code review 1: схема платежей

Плохой код:

```sql
CREATE TABLE payment_bad (id NUMBER, paid_on VARCHAR2(10), amount NUMBER, currency CHAR(10));
INSERT INTO payment_bad VALUES (1, '16.12.2026', 10.005, 'EUR');
INSERT INTO payment_bad VALUES (1, '2026-13-45', -5, 'eur');
SELECT id, paid_on, amount, '[' || currency || ']' AS currency FROM payment_bad ORDER BY paid_on;
```

```text
Table created.

1 row created.

1 row created.

        ID PAID_ON        AMOUNT CURRENCY
---------- ---------- ---------- ------------
         1 16.12.2026     10.005 [EUR       ]
         1 2026-13-45         -5 [eur       ]
```

Замечания ревьюера:

- дата в `VARCHAR2`: принято значение `2026-13-45`, сортировка идёт по символам;
- нет первичного ключа: два платежа с `id = 1`;
- `NUMBER` без точности и без `CHECK`: три знака после точки и отрицательная сумма;
- `CHAR(10)` для кода валюты дополняет его пробелами, регистр не проверен.

Исправленный код:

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

```text
Table created.

1 row created.

INSERT INTO payment (paid_on, amount, currency) VALUES (DATE '2026-12-16', -5, 'EUR')
*
ERROR at line 1:
ORA-02290: check constraint (LEARN.PAYMENT_AMOUNT_CK) violated
Help: https://docs.oracle.com/error-help/db/ora-02290/

INSERT INTO payment (paid_on, amount, currency) VALUES (DATE '2026-12-16', 5, 'eur')
*
ERROR at line 1:
ORA-02290: check constraint (LEARN.PAYMENT_CURRENCY_CK) violated
Help: https://docs.oracle.com/error-help/db/ora-02290/

        ID PAID_ON        AMOUNT CURRENCY
---------- ---------- ---------- ------------
         1 2026-12-16      10.01 EUR
```

Заметьте: `10.005` округлилось до `10.01` молча. Если лишние знаки — ошибка, проверяйте это до вставки.

## Вопросы с собеседований

**1. Как Oracle относится к пустой строке?**

<details><summary>Ответ</summary>

Как к `NULL` (для `VARCHAR2`).

</details>

**2. Что хранит `DATE`?**

<details><summary>Ответ</summary>

Дату и время до секунды, без пояса.

</details>

**3. Чем `NUMBER` отличается от `BINARY_DOUBLE`?**

<details><summary>Ответ</summary>

Десятичный точный против двоичного IEEE 754: второй быстрее в расчётах, но `0.1 + 0.2` не равно `0.3`.

</details>

**4. Identity или последовательность?**

<details><summary>Ответ</summary>

Identity — столбец с собственной последовательностью; отдельная последовательность нужна, если номер общий для таблиц или нужен до вставки.

</details>

**5. Почему в номерах есть пропуски?**

<details><summary>Ответ</summary>

Откаты, неудачные операторы, потеря кэша; `NEXTVAL` не транзакционен.

</details>

**6. Что происходит с транзакцией при DDL?**

<details><summary>Ответ</summary>

Она фиксируется до выполнения DDL, даже если сам DDL затем падает.

</details>

**7. Подвох: можно ли вставить две строки `(NULL, NULL)` в таблицу с `UNIQUE(a, b)`?**

<details><summary>Ответ</summary>

Да: ключи, целиком состоящие из `NULL`, не участвуют в проверке. А две `(1, NULL)` — нельзя.

</details>

**8. Когда пригодится отложенное ограничение?**

<details><summary>Ответ</summary>

Циклические ссылки, массовая перенумерация, загрузка в произвольном порядке.

</details>

**9. `CHAR` против `VARCHAR2`?**

<details><summary>Ответ</summary>

`CHAR` дополняет пробелами до длины; сравнение с `VARCHAR2` тогда не совпадает.

</details>

**10. Чем опасно неявное преобразование типов?**

<details><summary>Ответ</summary>

Ошибки на «грязных» данных, зависимость от `NLS`-настроек и неиспользуемый индекс.

</details>

## Шпаргалка

```text
''  is  NULL
DATE has time: use  >= d AND < d + 1
NUMBER(p,s) rounds extra decimals, rejects extra digits
VARCHAR2(n CHAR), not bytes
DDL commits
sequence: unique, not gapless
NULL sorts last in ASC, first in DESC
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/Data-Types.html)
- [SQL Language Reference: Nulls](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/Nulls.html)
- [SQL Language Reference: constraint](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/constraint.html)
- [SQL Language Reference: CREATE TABLE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-TABLE.html)
- [SQL Language Reference: CREATE SEQUENCE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-SEQUENCE.html)
- [Database Concepts: Tables and Table Clusters](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/tables-and-table-clusters.html)
