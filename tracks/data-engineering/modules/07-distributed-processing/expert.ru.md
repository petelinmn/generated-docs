---
title: "Распределённая обработка: экспертная теория"
lang: ru
track: data-engineering
kind: module
doc: expert
slug: 07-distributed-processing
part: 2
tags: [data-engineering, spark, distributed-processing, partitioning, shuffle, data-skew]
versions: "Python 3.13; Apache Spark 4 (по документации)"
status: draft
updated: 2026-12-30
---

# Распределённая обработка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## План выполнения

Catalyst оптимизирует логический план (проталкивание фильтров, выбор соединения) и строит физический; `df.explain()` показывает его. Tungsten управляет памятью в двоичном виде и генерирует код.

## Адаптивное выполнение

AQE использует статистику во время работы: объединяет мелкие партиции, меняет стратегию соединения, разбивает перекошенные партиции при соединении.

> ⚠️ Проверить: поведение и значения по умолчанию зависят от версии Spark.

## Отказоустойчивость

Потерянная партиция пересчитывается по родословной (lineage) преобразований.

## Подвохи

- Действие повторяет весь план без кэша.
- Недетерминированные функции дают разный результат при пересчёте.
- `repartition` перед записью влияет на число файлов.
- Нехватка памяти исполнителя выглядит как потеря исполнителя.
- Спекулятивные задачи требуют идемпотентной записи.

## Компромиссы

Код и гибкость против простоты SQL в хранилище.

## Code review

Плохо:

```python
rows = orders.collect()
total = sum(r["total"] for r in rows)
```

Замечания: все данные в драйвер.

Лучше:

```python
total = orders.agg(F.sum("total")).first()[0]
```

## Чек-лист code review

- Нет ли `collect` больших данных?
- Фильтры и столбцы до shuffle?
- Учтён ли перекос?
- Сколько файлов получится?

## Вопросы с собеседований

**1. Что такое партиция?**

<details><summary>Ответ</summary>

Единица параллелизма.

</details>

**2. Что вызывает shuffle?**

<details><summary>Ответ</summary>

Группировки, соединения, переразбиение.

</details>

**3. Что такое перекос?**

<details><summary>Ответ</summary>

Неравные партиции.

</details>

**4. Как его лечить?**

<details><summary>Ответ</summary>

Соль, broadcast, AQE.

</details>

**5. Ленивые вычисления?**

<details><summary>Ответ</summary>

План выполняется по действию.

</details>

**6. Broadcast join?**

<details><summary>Ответ</summary>

Малая таблица копируется всем.

</details>

**7. `repartition` против `coalesce`?**

<details><summary>Ответ</summary>

С полным shuffle против объединения.

</details>

**8. Что такое стадия?**

<details><summary>Ответ</summary>

Часть плана между shuffle.

</details>

**9. Как восстанавливаются потери?**

<details><summary>Ответ</summary>

Пересчётом по lineage.

</details>

**10. Почему Python UDF медленнее?**

<details><summary>Ответ</summary>

Передача между процессами и без оптимизации.

</details>

**11. Когда Spark не нужен?**

<details><summary>Ответ</summary>

Когда хватает одной машины.

</details>

## Шпаргалка

- Меньше данных до shuffle; следить за самой долгой задачей.

## Связанные материалы

- [Kubernetes](../../../kubernetes/overview.ru.md)

## Источники

- [Spark: Adaptive Query Execution](https://spark.apache.org/docs/latest/sql-performance-tuning.html#adaptive-query-execution)
- [Spark: Tuning](https://spark.apache.org/docs/latest/tuning.html)
