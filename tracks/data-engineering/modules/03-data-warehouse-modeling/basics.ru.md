---
title: "Моделирование хранилища: базовая теория"
lang: ru
track: data-engineering
kind: module
doc: basics
slug: 03-data-warehouse-modeling
part: 1
tags: [data-engineering, data-warehouse, dimensional-modeling, star-schema, scd, olap]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Моделирование хранилища: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL](../../../sql/overview.ru.md): `JOIN`, `GROUP BY` · **Время:** ~4 ч

## О чём этот модуль

Покупательница Анна переехала из Риги в Тарту. В базе магазина у неё теперь один адрес — новый. Вопрос «сколько продано в Риге в феврале» внезапно даёт другое число, чем месяц назад, хотя февраль давно закончился.

К концу модуля читатель может спроектировать таблицы фактов и измерений и сохранить историю изменений.

## Модель

Факт — строка кассового чека: что, когда, сколько. Измерения — справочники вокруг: кто покупатель, какой товар, какой день. Чек в центре, справочники лучами — получается **звезда**.

```mermaid
erDiagram
  DIM_CUSTOMER ||--o{ FACT_SALES : buys
  DIM_PRODUCT ||--o{ FACT_SALES : sold
  DIM_DATE ||--o{ FACT_SALES : on
  FACT_SALES {
    int order_id
    int customer_key
    int product_key
    date order_date
    decimal amount
  }
```

## Основные понятия

**OLTP** — оперативная обработка: много коротких записей и чтений по ключу. **OLAP** — аналитическая: немного тяжёлых запросов по миллионам строк.

**Нормализация** — каждое знание хранится один раз. Хорошо для OLTP; в аналитике оборачивается десятком соединений.

**Таблица фактов** — события с числами: продажи, платежи, визиты.

**Измерение** — описания, по которым фильтруют и группируют.

**Зерно** (grain) — что означает одна строка фактов: «одна позиция заказа» или «один заказ».

**Суррогатный ключ** — собственный ключ строки измерения, не зависящий от идентификатора источника.

**SCD** (slowly changing dimension) — медленно меняющееся измерение: правило, что делать при изменении атрибута.

## Порядок проектирования

1. Выбрать процесс: продажи.
2. Объявить зерно: одна позиция заказа.
3. Выбрать измерения: дата, покупатель, товар.
4. Выбрать факты: количество, сумма.

Зерно — первым. Если в одной таблице смешать строки-позиции и строки-заказы, любая сумма станет неверной.

## Типы SCD

| Тип | Что делаем при переезде | История |
|---|---|---|
| 1 | перезаписываем город | теряется |
| 2 | закрываем старую строку, добавляем новую | полная |
| 3 | колонка «прежний город» | один шаг |

Тип 2 — поэтому у одного `customer_id` несколько строк с разными `customer_key`, и нужен суррогатный ключ: факт ссылается на версию, действовавшую в момент продажи.

## Одна продажа, два ответа

```python
import duckdb

con = duckdb.connect()
con.execute("""
CREATE TABLE dim_customer (customer_key INTEGER, customer_id VARCHAR, city VARCHAR,
                           valid_from DATE, valid_to DATE, is_current BOOLEAN);
CREATE TABLE fact_sales (order_id INTEGER, customer_key INTEGER, order_date DATE, amount DECIMAL(10,2));
INSERT INTO dim_customer VALUES
 (1, 'anna', 'Riga',  '2025-01-01', '2026-03-01', false),
 (2, 'anna', 'Tartu', '2026-03-01', '9999-12-31', true),
 (3, 'boris','Riga',  '2025-01-01', '9999-12-31', true);
INSERT INTO fact_sales VALUES
 (10, 1, '2026-02-10', 40), (11, 3, '2026-02-15', 10), (12, 2, '2026-03-05', 25);
""")

print("by city at the time of sale:")
for row in con.execute("""SELECT d.city, sum(f.amount) FROM fact_sales f
    JOIN dim_customer d USING (customer_key) GROUP BY d.city ORDER BY d.city""").fetchall():
    print("  ", row[0], float(row[1]))

print("by the customer's current city:")
for row in con.execute("""SELECT now.city, sum(f.amount) FROM fact_sales f
    JOIN dim_customer d USING (customer_key)
    JOIN dim_customer now ON now.customer_id = d.customer_id AND now.is_current
    GROUP BY now.city ORDER BY now.city""").fetchall():
    print("  ", row[0], float(row[1]))

print("join on customer_id by mistake:",
      float(con.execute("""SELECT sum(f.amount) FROM fact_sales f
          JOIN dim_customer d0 USING (customer_key)
          JOIN dim_customer d ON d.customer_id = d0.customer_id""").fetchone()[0]))
```

```text
by city at the time of sale:
   Riga 50.0
   Tartu 25.0
by the customer's current city:
   Riga 10.0
   Tartu 65.0
join on customer_id by mistake: 140.0
```

Разбор:

- Анна купила на 40, живя в Риге, и на 25 — уже в Тарту. Соединение по `customer_key` относит каждую продажу к городу того времени.
- Если нужен «текущий город всех её покупок», это второе соединение по `customer_id` и `is_current`. Оба ответа верны — это разные вопросы.
- Соединение по `customer_id` без условия на версию умножило строки: 140 вместо 75. Запрос не упал и не предупредил.

Последнее — самая частая ошибка в хранилищах. Проверка: сумма после соединения должна совпадать с суммой по таблице фактов.

## Звезда или что-то другое

| Схема | Плюс | Минус |
|---|---|---|
| звезда | простые запросы, понятна аналитикам | повторы в измерениях |
| снежинка | измерения нормализованы | больше соединений |
| одна широкая таблица | без соединений | дубли, трудно менять |
| нормализованная (3NF) | нет противоречий | сложна для отчётов |

В колоночных хранилищах повторы сжимаются хорошо, поэтому денормализация стоит дёшево.

## Когда не нужно

Маленький проект с одной базой: [представления](../../../sql/overview.ru.md) дают те же удобные «таблицы» без загрузки. Модель по измерениям окупается, когда источников и потребителей несколько и важна история.

## Попробуйте сами

<details>
<summary>Замените тип 2 на тип 1: оставьте Анне одну строку с Тарту.</summary>

Все 65 уйдут в Тарту, и отчёт за февраль изменится задним числом.

</details>

<details>
<summary>Добавьте продажу с <code>customer_key = 99</code>.</summary>

Внутреннее соединение молча выбросит её, и сумма по городам станет меньше суммы фактов. Поэтому заводят строку «неизвестный покупатель».

</details>

<details>
<summary>Соедините по дате: <code>order_date BETWEEN valid_from AND valid_to</code>.</summary>

В день переезда подойдут обе строки: `BETWEEN` включает обе границы. Нужен полуинтервал `>= valid_from AND < valid_to`.

</details>

## Ошибки новичка

- ❌ Не объявить зерно.
- ❌ Складывать остатки по дням, как выручку.
- ❌ Использовать идентификатор источника вместо суррогатного ключа при SCD 2.
- ❌ `NULL` во внешнем ключе факта.
- ❌ Не сверять суммы после соединений.

## Итоги

- Факты — числа событий, измерения — их контекст.
- Зерно определяется до колонок.
- SCD 2 сохраняет прошлое.
- Соединения проверяются сверкой сумм.

**Дальше:** как наполнять эти таблицы, не перечитывая всё каждый раз — [модуль 04](../04-loading-strategies/overview.ru.md). Виды фактов — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Проектирование схем в PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [Kimball Group: Dimensional modeling techniques](https://www.kimballgroup.com/data-warehouse-business-intelligence-resources/kimball-techniques/dimensional-modeling-techniques/)
- [Microsoft: Star schema](https://learn.microsoft.com/en-us/power-bi/guidance/star-schema)
