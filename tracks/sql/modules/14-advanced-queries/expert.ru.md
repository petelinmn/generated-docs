---
title: "Продвинутые запросы: экспертная теория"
lang: ru
track: sql
kind: module
doc: expert
slug: 14-advanced-queries
part: 3
tags: [gaps-and-islands, top-n-per-group, pivot, sessionization, deduplication, recursive-cte, window-functions, json-aggregation, percentile, generate-series]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Продвинутые запросы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Почему приёмы работают.** Gaps and islands опирается на то, что в последовательности без пропусков `value - row_number` постоянно; при пропуске разность скачет. Это сводит поиск «серий» к обычной группировке. Сессии используют два шага оконных функций: `lag` вычисляет границу, `sum() OVER (ORDER BY ...)` превращает границы в идентификаторы групп (кумулятивная сумма единиц).

**Стоимость.** Оконные функции сортируют вход по ключам `PARTITION BY`/`ORDER BY`; вложенные окна с разными ключами — несколько сортировок. Индекс `(partition, order)` может убрать сортировку. `LATERAL` с `LIMIT` на группу — вложенный цикл: эффективен при индексе по ключу группы и сортировке, но выполняется по разу на группу.

**Рекурсия по графу.** Рекурсивный CTE строит все пути, а не кратчайшие: число путей растёт экспоненциально, а при цикле рекурсия бесконечна (защита: `CYCLE`, накопление пути и условие `NOT dst = ANY(route)`, ограничение глубины). Для весовых кратчайших путей на больших графах SQL не лучший инструмент.

**Pivot.** Набор столбцов определяется на этапе разбора, поэтому динамический pivot требует генерации SQL (или расширения `tablefunc.crosstab`). Альтернатива — вернуть длинный формат и свернуть в приложении.

**Дедупликация.** `DELETE ... WHERE id IN (SELECT ... rn > 1)` требует ключа строки. Без ключа можно использовать системный столбец `ctid`, но он нестабилен между операциями и не годится для постоянных ссылок. Затем добавьте уникальный индекс, чтобы дубликаты не вернулись.

**Корректность.** Перед выполнением удалений проверяйте выборку: запрос `SELECT` с тем же условием, затем `BEGIN; DELETE ... RETURNING ...; ROLLBACK/COMMIT`.

## Справочник

| Задача | Шаблон |
|---|---|
| Top-N на группу | `row_number() OVER (PARTITION BY g ORDER BY x DESC)` + фильтр; `LATERAL ... LIMIT N` |
| Один лучший на группу | `DISTINCT ON`, `array_agg(... ORDER BY ...)[1]` |
| Серии | `value - row_number()` как ключ группы |
| Сессии | `lag` → `CASE` → `sum() OVER` |
| Pivot | `agg(...) FILTER (WHERE ...)` |
| Unpivot | `CROSS JOIN LATERAL (VALUES ...)` |
| Дубликаты | `row_number() OVER (PARTITION BY ключ ORDER BY ...)`, `rn > 1` |
| Календарь | `generate_series` + `LEFT JOIN` |
| Carry forward | коррелированный подзапрос / `LATERAL` / оконный `last_value ... IGNORE NULLS` (не в PostgreSQL) |
| Медиана | `percentile_cont(0.5) WITHIN GROUP (ORDER BY x)` |
| Путь в графе | `WITH RECURSIVE` + массив пути |
| JSON из строк | `json_agg`, `jsonb_agg`, `jsonb_build_object` |

## Подвохи

### Подвох 1. Серии с повторами дат

Если на один день несколько строк, `row_number()` сломает приём: предварительно сделайте `DISTINCT` по дню или используйте `dense_rank()`.

### Подвох 2. `ORDER BY` в оконной сумме при совпадающих значениях

При одинаковых `ts` стандартная рамка `RANGE` объединит строки; добавьте уникальный ключ (`ORDER BY ts, id`).

### Подвох 3. Pivot с неизвестным набором значений

Пропущенный квартал даёт `NULL` (проверено), а новые значения требуют менять запрос.

### Подвох 4. Удаление дубликатов без проверки

Выполняйте `SELECT` и `DELETE ... RETURNING` в транзакции: удалены именно старые строки `id` 1 и 2 (проверено).

### Подвох 5. Бесконечная рекурсия графа

В графе с циклом запрос не завершится; используйте `CYCLE` или проверку `NOT dst = ANY(route)`.

### Подвох 6. Порядок ключей в `jsonb`

`jsonb` переупорядочил ключи (`items` перед `category`, проверено); для порядка ключей используйте `json`.

## Чек-лист code review

- [ ] Для top-N и дубликатов есть детерминированный `ORDER BY` с тайбрейкером.
- [ ] Приём «серий» применяется к данным, где значение уникально в группе.
- [ ] Рекурсия по графам защищена от циклов и ограничена по глубине.
- [ ] Удаления дубликатов проверены `SELECT` и выполнены в транзакции.
- [ ] Сложный запрос разбит на именованные CTE с понятными именами.
- [ ] Для частых отчётных запросов проверен план и индексы под `PARTITION BY`/`ORDER BY`.

## Вопросы с собеседований

**1. Как найти непрерывные серии дат?**

<details><summary>Ответ</summary>

Сгруппировать по `date - row_number() OVER (PARTITION BY ... ORDER BY date)`: внутри серии значение постоянно.

</details>

**2. (Подвох) (Подвох) Что сломается, если в день две записи?**

<details><summary>Ответ</summary>

`row_number()` сдвинется, серия «разорвётся»; нужно сначала свести к одной записи на день.

</details>

**3. Как разделить события на сессии?**

<details><summary>Ответ</summary>

`lag` и `CASE` отмечают начало новой сессии при паузе, затем `sum() OVER` нумерует сессии.

</details>

**4. Как сделать pivot в PostgreSQL?**

<details><summary>Ответ</summary>

Условной агрегацией: `sum(x) FILTER (WHERE col = 'v')` на каждое значение (или `crosstab` из `tablefunc`).

</details>

**5. (Подвох) (Подвох) Почему дни без данных пропадают из отчёта?**

<details><summary>Ответ</summary>

Группировка по существующим строкам; нужен календарь `generate_series` и `LEFT JOIN`.

</details>

**6. Чем `percentile_cont` отличается от `percentile_disc`?**

<details><summary>Ответ</summary>

`cont` интерполирует (15), `disc` возвращает реальное значение из набора (10) — проверено на ценах.

</details>

**7. Как удалить дубликаты, оставив самую свежую запись?**

<details><summary>Ответ</summary>

Пронумеровать `row_number() OVER (PARTITION BY ключ ORDER BY created DESC)` и удалить `rn > 1`.

</details>

**8. (Подвох) (Подвох) Всегда ли рекурсивный CTE находит кратчайший путь?**

<details><summary>Ответ</summary>

Нет: он перебирает все пути, кратчайший выбирается отдельным `min`; в графе с циклом не завершится.

</details>

**9. `LATERAL` или `row_number()` для top-N?**

<details><summary>Ответ</summary>

`LATERAL` эффективен при индексе и малом числе групп; `row_number()` читает всё один раз и проще переносится.

</details>

**10. (Подвох) (Подвох) Какой порядок ключей вернёт `jsonb_build_object`?**

<details><summary>Ответ</summary>

Порядок `jsonb` — по длине и значению ключа, не по порядку вставки (проверено).

</details>

**11. Как получить значение «из строки с максимумом» без окна?**

<details><summary>Ответ</summary>

`(array_agg(name ORDER BY price DESC))[1]` или `DISTINCT ON`.

</details>

## Шпаргалка

```text
top-N: row_number()/LATERAL   серии: d - row_number()
сессии: lag→CASE→sum() OVER   pivot: FILTER, unpivot: LATERAL VALUES
дубли: rn>1   календарь: generate_series + LEFT JOIN
медиана: percentile_cont   граф: WITH RECURSIVE + CYCLE
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [PostgreSQL: Window Functions](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: WITH Queries](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: Set Returning Functions (generate_series)](https://www.postgresql.org/docs/17/functions-srf.html)
- [PostgreSQL: JSON Functions](https://www.postgresql.org/docs/17/functions-json.html)
