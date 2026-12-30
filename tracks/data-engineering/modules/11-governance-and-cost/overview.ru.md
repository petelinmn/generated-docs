---
title: "Управление данными и стоимость"
lang: ru
track: data-engineering
kind: module
doc: overview
slug: 11-governance-and-cost
part: 3
levels: [1, 2, 3, 4]
tags: [data-engineering, data-governance, data-catalog, pii, access-control, cost-optimization]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Управление данными и стоимость

🌐 **Русский** · [English](overview.en.md)

## Коротко

Когда таблиц и людей много, нужно знать, что где лежит, кто за это отвечает, кому это можно видеть, как долго хранить и сколько это стоит.

## Ключевые идеи

- У каждого набора есть владелец.
- Персональные данные собирают по минимуму и защищают.
- Обычный хеш не скрывает угадываемые значения.
- Расходы определяются объёмом читаемого и хранимого.

## Минимальный пример

```python
hmac.new(key, email.encode(), hashlib.sha256).hexdigest()
```

## Когда это нужно

- ✅ Есть персональные данные, несколько команд или заметный счёт.
- ❌ Тяжёлые комитеты ради пяти таблиц.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | владельцы, каталог, доступ, персональные данные, расходы |
| [2. Продвинутая теория](advanced.ru.md) | маскирование, сроки хранения, lineage |
| [3. Экспертная теория](expert.ru.md) | псевдонимизация, удаление, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn data-engineering 11-governance-and-cost level 5` |
| 6. Тесты | ещё не создан — `/learn data-engineering 11-governance-and-cost level 6` |

## Связанные материалы

- Раньше: [09 · Data lake и lakehouse](../09-data-lake-and-lakehouse/overview.ru.md), [10 · Качество данных](../10-data-quality/overview.ru.md)
- [Криптография](../../../cryptography/overview.ru.md), [Безопасность приложений](../../../application-security/overview.ru.md)
