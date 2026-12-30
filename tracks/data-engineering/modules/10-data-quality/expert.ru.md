---
title: "Качество данных: экспертная теория"
lang: ru
track: data-engineering
kind: module
doc: expert
slug: 10-data-quality
part: 3
tags: [data-engineering, data-quality, data-contracts, data-observability, data-testing]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Качество данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Приоритеты

Проверяют прежде всего то, по чему принимают решения. SLO на данные: свежесть, полнота, доля дней без инцидентов.

## Инциденты

Обнаружить → остановить распространение → оценить затронутые отчёты по lineage → исправить и пересчитать → разобрать причины.

## Сверка

Счётчики и суммы по периодам, контрольные суммы по ключам.

## Подвохи

- `NULL` не проходит ни `< 0`, ни `>= 0`.
- `unique` не считает дубли `NULL`.
- Проверка на выборке пропускает редкое.
- Свежесть по времени загрузки скрывает старые данные.
- Пороги устаревают с ростом бизнеса.

## Компромиссы

Строгость против доступности: остановка конвейера тоже ущерб.

## Code review

Плохо:

```python
df = df.dropna()
df = df[df.total >= 0]
publish(df)
```

Замечания: строки исчезают без следа; пустой результат будет опубликован.

Лучше: плохие — в карантин с причиной, проверить долю и объём, затем публиковать.

## Чек-лист code review

- Что проверяется и чего нет?
- Проверен ли объём?
- Что происходит при провале?
- Кому придёт сигнал?

## Вопросы с собеседований

**1. Измерения качества?**

<details><summary>Ответ</summary>

Уникальность, полнота, корректность, согласованность, свежесть.

</details>

**2. Почему зелёный конвейер недостаточен?**

<details><summary>Ответ</summary>

Он проверяет выполнение, а не содержимое.

</details>

**3. Слепое пятно проверок строк?**

<details><summary>Ответ</summary>

Пустые данные.

</details>

**4. Что такое контракт?**

<details><summary>Ответ</summary>

Гарантии поставщика.

</details>

**5. Карантин?**

<details><summary>Ответ</summary>

Отложенные плохие строки.

</details>

**6. Write–audit–publish?**

<details><summary>Ответ</summary>

Проверка до публикации.

</details>

**7. Как задать порог объёма?**

<details><summary>Ответ</summary>

По истории с учётом сезонности.

</details>

**8. Кто владелец качества?**

<details><summary>Ответ</summary>

Назначенный владелец набора, обычно поставщик.

</details>

**9. Как бороться с усталостью от тревог?**

<details><summary>Ответ</summary>

Разделять важность, удалять бесполезные.

</details>

**10. Зачем lineage при инциденте?**

<details><summary>Ответ</summary>

Найти затронутое.

</details>

**11. Проверка `NULL`?**

<details><summary>Ответ</summary>

Только `IS NULL`.

</details>

## Шпаргалка

- Ключ, пропуски, диапазон, связи, свежесть, объём — и действие.

## Связанные материалы

- [Observability](../../../observability/overview.ru.md)

## Источники

- [Google SRE: Service level objectives](https://sre.google/sre-book/service-level-objectives/)
- [dbt: Source freshness](https://docs.getdbt.com/docs/deploy/source-freshness)
