---
title: "Моделирование хранилища: экспертная теория"
lang: ru
track: data-engineering
kind: module
doc: expert
slug: 03-data-warehouse-modeling
part: 1
tags: [data-engineering, data-warehouse, dimensional-modeling, star-schema, scd, olap]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Моделирование хранилища: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Подходы к хранилищу

| Подход | Идея |
|---|---|
| Kimball | витрины по измерениям, общие измерения |
| Inmon | нормализованное ядро, витрины из него |
| Data Vault | hubs, links, satellites; только добавление |

## Поздние данные

Поздний факт ищет версию измерения по дате события. Поздно узнанное измерение: сначала строка-заглушка, затем уточнение.

## Две оси времени

Когда факт был верен и когда о нём узнали (bitemporal) — нужно для воспроизведения отчёта «как на тот день».

## Подвохи

- Fan-out при соединении один-ко-многим.
- Пересчёт суррогатных ключей ломает факты.
- `BETWEEN` на границах.
- Средние от средних неверны.
- `count(DISTINCT ...)` не складывается между группами.

## Компромиссы

Гибкость к новым источникам (Data Vault) против простоты запросов (звезда).

## Code review

Плохо:

```sql
SELECT c.city, sum(o.total) FROM orders o
JOIN order_items i USING (order_id) JOIN customers c USING (customer_id)
GROUP BY c.city;
```

Замечания: сумма заказа умножается на число позиций; город текущий, а не на момент продажи.

Лучше: суммировать сумму позиций из факта с зерном «позиция» и соединять по суррогатному ключу.

## Чек-лист code review

- Объявлено ли зерно?
- Не размножает ли соединение строки?
- Какая версия измерения нужна вопросу?
- Что с неизвестными ключами?

## Вопросы с собеседований

**1. OLTP против OLAP?**

<details><summary>Ответ</summary>

Короткие операции против тяжёлого анализа.

</details>

**2. Факт против измерения?**

<details><summary>Ответ</summary>

Числа события против описаний.

</details>

**3. Что такое зерно?**

<details><summary>Ответ</summary>

Смысл одной строки.

</details>

**4. Звезда против снежинки?**

<details><summary>Ответ</summary>

Денормализованные измерения против нормализованных.

</details>

**5. Что такое SCD 2?**

<details><summary>Ответ</summary>

Новая строка на каждую версию.

</details>

**6. Зачем суррогатный ключ?**

<details><summary>Ответ</summary>

Версии и независимость от источника.

</details>

**7. Что такое fan-out?**

<details><summary>Ответ</summary>

Размножение строк при соединении.

</details>

**8. Аддитивные факты?**

<details><summary>Ответ</summary>

Складываются по всем измерениям.

</details>

**9. Накопительный снимок?**

<details><summary>Ответ</summary>

Строка обновляется по этапам процесса.

</details>

**10. Общие измерения?**

<details><summary>Ответ</summary>

Позволяют сравнивать процессы.

</details>

**11. Что такое Data Vault?**

<details><summary>Ответ</summary>

Ключи, связи и атрибуты раздельно, с историей.

</details>

## Шпаргалка

- Процесс → зерно → измерения → факты; сверять суммы.

## Связанные материалы

- [ClickHouse](../../../clickhouse/overview.ru.md)

## Источники

- [Kimball: Slowly changing dimensions](https://www.kimballgroup.com/2008/08/slowly-changing-dimensions/)
- [Data Vault Alliance](https://datavaultalliance.com/)
