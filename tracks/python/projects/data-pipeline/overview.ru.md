---
title: "Проект: ETL-пайплайн"
lang: ru
track: python
kind: project
doc: overview
slug: data-pipeline
part: 2
tags: [etl, pandas, polars, data-analysis, testing]
status: draft
updated: 2026-12-04
---

# Проект: ETL-пайплайн

🌐 **Русский** · [English](overview.en.md)

> Строим пайплайн, который загружает CSV с продажами, чистит данные, считает показатели и сохраняет отчёт. Закрепляет файлы, анализ данных, типы и тестирование.

**Закрепляет модули:** [11 · Файлы и ввод-вывод](../../modules/11-files-and-io/overview.ru.md), [09 · Аннотации типов](../../modules/09-type-hints/overview.ru.md), [12 · Тестирование pytest](../../modules/12-testing-pytest/overview.ru.md), [21 · Анализ данных](../../modules/21-data-analysis/overview.ru.md)  
**Помогут материалы:** [Pydantic](../../libraries/pydantic/overview.ru.md), [structlog](../../libraries/structlog/overview.ru.md), [tenacity](../../libraries/tenacity/overview.ru.md), [Рецепт: настройка логирования](../../recipes/logging-setup/overview.ru.md)  
**Время:** ~6–8 ч

## Требования

### Обязательные

- Вход: CSV `sales.csv` (`order_id`, `date`, `region`, `amount`, `status`); выход: `report.json` и `daily.csv`.
- Этапы `extract` → `transform` → `load` — отдельные функции без скрытого состояния.
- Очистка: дубли по `order_id`, пустые суммы, неверные даты и статусы (в отчёте — число отброшенных строк по причинам).
- Показатели: выручка по регионам и по дням, средний чек; результат детерминирован.
- Тесты `pytest` на маленьких таблицах для каждого этапа; запуск как команда `python -m pipeline`.

### Дополнительные

- Проверка строк моделью Pydantic.
- Обработка файла частями (`chunksize`) для больших данных.
- Идемпотентный запуск: повтор не дублирует результат.
- Структурные логи этапов с числом строк.

## Архитектура

```mermaid
flowchart LR
    IN[(sales.csv)] --> E[extract]
    E --> T[transform: clean + aggregate]
    T --> L[load]
    L --> R[(report.json)]
    L --> D[(daily.csv)]
    T --> Q[rejected rows by reason]
    Q --> R
```

Каждая стадия принимает и возвращает таблицу: так её легко тестировать на маленьком примере.

## Этапы

1. Сгенерируйте тестовый `sales.csv` с грязными строками.
2. `extract`: чтение с явными типами и разбором дат.
3. `transform`: очистка с подсчётом отбракованных; агрегации.
4. `load`: запись отчёта и `daily.csv` (атомарно).
5. Командный запуск и параметры (вход, выход).
6. Тесты каждого этапа на маленьких таблицах.
7. Дополнительно: Pydantic, чанки, идемпотентность, логи.
8. README с описанием формата данных.

## Критерии готовности

- `uv run pytest` проходит; тесты не читают реальные файлы пользователя.
- Два запуска на одном входе дают одинаковые файлы.
- Сумма принятых и отброшенных строк равна числу строк входа.
- Данные и результаты не коммитятся (`.gitignore`).

## Подсказки

<details><summary>Застрял на этапе 3</summary>

Считайте причины отбраковки маской: `bad_amount = df["amount"].isna()`; затем отбросьте и посчитайте `bad_amount.sum()` ([21 · Анализ данных](../../modules/21-data-analysis/overview.ru.md)). Дубли — `df.duplicated("order_id")`.

</details>

## Решение

Ваш код — в [src/](src/).
