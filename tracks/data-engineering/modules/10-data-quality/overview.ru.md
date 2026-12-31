---
title: "Качество данных"
lang: ru
track: data-engineering
kind: module
doc: overview
slug: 10-data-quality
part: 3
levels: [1, 2, 3, 4]
tags: [data-engineering, data-quality, data-contracts, data-observability, data-testing]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Качество данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Конвейер может отработать без ошибок и привезти неверные данные. Проверки качества — это запросы, которые ищут плохие строки и останавливают публикацию или предупреждают.

## Ключевые идеи

- Успешный запуск не означает верные данные.
- Проверяют уникальность, полноту, диапазоны, связи, свежесть и объём.
- Пустая таблица проходит почти все проверки строк.
- Для каждой проверки решено, что делать при провале.

## Минимальный пример

```sql
SELECT id FROM orders GROUP BY id HAVING count(*) > 1;
```

## Когда это нужно

- ✅ Всегда, когда по данным принимают решения.
- ❌ Сотни проверок, на которые никто не реагирует.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | измерения качества, проверки, реакция на провал |
| [2. Продвинутая теория](advanced.ru.md) | контракты, аномалии объёма, карантин |
| [3. Экспертная теория](expert.ru.md) | приоритеты, инциденты, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn data-engineering 10-data-quality level 5` |
| 6. Тесты | ещё не создан — `/learn data-engineering 10-data-quality level 6` |

## Связанные материалы

- Раньше: [06 · dbt](../06-transformations-with-dbt/overview.ru.md)
- Дальше: [11 · Управление данными и стоимость](../11-governance-and-cost/overview.ru.md)
- [Observability](../../../observability/overview.ru.md)
- [05 · Очистка данных (pandas)](../../../pandas/modules/05-cleaning/overview.ru.md)
- [12 · Надёжные конвейеры (pandas)](../../../pandas/modules/12-reliable-pipelines/overview.ru.md)
