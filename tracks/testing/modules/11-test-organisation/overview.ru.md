---
title: "Организация тестов"
lang: ru
track: testing
kind: module
doc: overview
slug: 11-test-organisation
part: 2
levels: [1, 2, 3, 4]
tags: [test-organisation, test-data-builder, pytest-markers, parallel-testing]
versions: "Python 3.15, pytest 9, pytest-xdist 3.9"
status: draft
updated: 2026-12-16
---

# Организация тестов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Набор тестов — тоже код, который надо поддерживать. **Билдеры** тестовых данных убирают шум, структура повторяет структуру кода, **маркеры** делят тесты по скорости, **параллельный запуск** держит обратную связь быстрой.

## Ключевые идеи

- Тесты поддерживают как код
- Билдеры убирают шум
- Маркеры делят набор
- Быстрая обратная связь
- Параллельность требует изоляции

## Минимальный пример

```python
from builders import an_order


def test_total_is_the_sum_of_lines():
    assert an_order(lines=(10, 5)).total == 15  # only what matters is written


def test_new_order_is_not_paid():
    assert not an_order().paid
```

```text
..                                                                       [100%]
2 passed in 0.54s
```

## Когда это нужно

- **Нужно:** набор из сотен тестов и несколько людей.
- **Рано:** пять тестов не требуют архитектуры.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | билдеры и структура |
| [2. Продвинутая](advanced.ru.md) | маркеры, параллельность, медленные тесты |
| [3. Экспертная](expert.ru.md) | xdist и этапы CI |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: E2E и UI-тесты](../12-e2e-and-ui-tests/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
- [Дизайн тестов](../05-test-design/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
